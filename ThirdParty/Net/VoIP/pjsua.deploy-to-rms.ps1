
# Integration pjsua.exe into RMS:
# - The utility will be copied from the script placement folder to the component folder ($PathToFolder)
# - A new firewall rule for incoming connections will be created for the utility. If the rule already exists - it will be updated.
function Setup-Pjsua($PathToFolder, $RuleName) {
	
	$targetPath = $PathToFolder+"pjsua.exe"
	$srcPath = (split-path -parent $PSCommandPath) + "\pjsua.exe"
	
	Write-Host "Setup for $targetPath"
	
	if (!(Test-Path -Path $srcPath)) {
		Write-Host "pjsua.exe doesn't exist at $srcPath !" -ForegroundColor Red
		return $false
	}
	
	if (!(Test-Path -Path $PathToFolder)) {
		Write-Host "Folder $PathToFolder doesn't exist!" -ForegroundColor Red
		return $false
	}
	
	Copy-Item $srcPath $PathToFolder -force
	
	if([Environment]::OSVersion.Version -ge (new-object 'Version' 6,3)){
		#windows 8.1+ 
		$rules = Get-NetFirewallRule
		if (-not $rules.DisplayName.Contains($RuleName)) {
			New-NetFirewallRule -DisplayName $RuleName -Direction Inbound -Action Allow -Program $targetPath
			Write-Host "A new rule $RuleName created"
		}
		else {
			Get-NetFirewallrule -DisplayName $RuleName | Set-NetFirewallRule -Direction Inbound -Action Allow -Program $targetPath
			Write-Host "Rule $RuleName updated"
		}
	}
	else{	
		#support old windows 7 PowerShelll versions (use netsh advfirewall instead *FirewallRule)
		netsh advfirewall firewall show rule name="$RuleName" > nil
		if (-not $LASTEXITCODE -eq 0) {
			netsh advfirewall firewall add rule name="$RuleName" dir=in action=allow program="$targetPath"
			Write-Host "A new rule $RuleName created"
		}
		else {
			netsh advfirewall firewall set rule name="$RuleName" new  dir=in action=allow program="$targetPath"
			Write-Host "Rule $RuleName updated"			
		}
	}
	return $true
}

# Looking the component's folder from registry entries
function Setup-Component($SoftwareBrandName, $ComponentName, $RuleName) {

	$RegPath = "HKLM:\SOFTWARE\$SoftwareBrandName\$ComponentName\"
	$ReqKey = "Path"
	
	if(Get-ItemProperty -Path $RegPath -ErrorAction Ignore){
		$ProductPath = Get-ItemProperty -Path $RegPath  | select -ExpandProperty $ReqKey  
		Write-Host "Detected component at $ProductPath"
		return (Setup-Pjsua $ProductPath "$SoftwareBrandName$RuleName (pjsua.exe)")[-1]
	}
	return $false
}

# Call back&front setup for specified brand
function Setup-AllComponents($SoftwareBrandName) {
	$res = (Setup-Component $SoftwareBrandName "RMS\BackOffice" "RMS Office")[-1]
	$res = (Setup-Component $SoftwareBrandName "Chain\BackOffice" "Chain Office")[-1] -or $res
	$res = (Setup-Component $SoftwareBrandName "RMS\Front" "Front")[-1] -or $res
	return $res
}


Write-Host "Starting integration pjsua.exe into RMS"

# For old powerShell versions (win7) functions always returns object[] instead a simple bool/int types. 
# We use slice [-1] that mean 'take last' for get a real returned value - this is necessary to be able to work correctly in any powerShell versions
$res = (Setup-AllComponents "iiko")[-1] 
$res = (Setup-AllComponents "syrve" )[-1] -or $res

if(-not $res){
	Write-Host "Can't locate any installed component for apply settings" -ForegroundColor Red
}
else{
	Write-Host "Components updated" -ForegroundColor Green
}


