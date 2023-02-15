
# Integration pjsua.exe into RMS:
# - The utility will be copied from the script placement folder to the component folder ($PathToFolder)
# - A new firewall rule for incoming connections will be created for the utility. If the rule already exists - it will be updated.

#starting with this windows version the NetFirewallRule command set is supported (use netsh for older versions) 
Set-Variable "Windows8.1" -Option Constant -Value (new-object 'Version' 6,3)

# Copy utility to the specified component's folder and create/update firewall rule
function Deploy-Pjsua($PathToFolder, $RuleName) {
	
	$targetPath = Join-Path -Path $PathToFolder -ChildPath "pjsua.exe"
	
	Write-Host "Deploy for $targetPath"
	
	if (!(Test-Path -Path $PathToFolder)) {
		throw "Folder $PathToFolder doesn't exist!"
	}
	
	Copy-Item $pjsuaSrcPath $PathToFolder -force
	
	if([Environment]::OSVersion.Version -ge ${Windows8.1}){
		#windows 8.1+ 
		$rules = Get-NetFirewallRule
		if (-not $rules.DisplayName.Contains($RuleName)) {
			New-NetFirewallRule -DisplayName $RuleName -Direction Inbound -Action Allow -Program $targetPath
			Write-Host "A new rule $RuleName created"
		}
		else {
			Get-NetFirewallRule -DisplayName $RuleName | Set-NetFirewallRule -Direction Inbound -Action Allow -Program $targetPath
			Write-Host "Rule $RuleName updated"
		}
	}
	else{
		#support old (windows 7) PowerShelll versions  - use netsh advfirewall instead *FirewallRule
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
		try {
			return (Deploy-Pjsua $ProductPath $RuleName)
		}
		catch [Exception]{
			Write-Host $_.Exception.Message -ForegroundColor Red
			return $false
		}
	}
	return $false
}

# Call back&front setup for specified brand
function Setup-AllComponents($SoftwareBrandName, $VendorName) {
	$res = (Setup-Component $SoftwareBrandName "RMS\BackOffice" $VendorName"RMS Office (pjsua.exe)")
	$res = (Setup-Component $SoftwareBrandName "Chain\BackOffice" $VendorName"Chain Office (pjsua.exe)") -or $res
	$res = (Setup-Component $SoftwareBrandName "RMS\Front" $VendorName"Front (pjsua.exe)") -or $res
	return $res
}

function Search-RegistryLocator { 
    [CmdletBinding()] 
    param( 
        [Parameter(Mandatory, Position=0, ValueFromPipelineByPropertyName)] 
        # Registry path to search 
        [string] $Path, 
        # Specifies a regex that will be checked against value names only 
        [string] $ValueNameRegex, 
        # Specifies a regex that will be checked against value data only 
        [string] $ValueDataRegex 
    ) 
    process { 
		Get-ChildItem $Path -Recurse |  
			ForEach-Object { 
				$Key = $_ 
				if ($Key.GetValueNames() -match $ValueNameRegex -And ($Key.GetValueNames() | % { $Key.GetValue($_) }) -match $ValueDataRegex) {
					return [PSCustomObject] @{ 
							Key = $Key 
						} 
				}
			} 
    } 
}

#Get vendor name from Bundle Uninstall information
function FindVendorName() {
	
	#Upgrade codes for products - for actual values look at Resto.Common.Deployment.WixBundleDeployment.ProductUpgradeCodeGuid (file \BackOffice\Common\src\Deployment\WixBundleDeployment.cs)
	$productUpgradeCodeValueName = "BundleUpgradeCode"
	$productUpgradeCodeGuids = @(
		"{0A03243D-AAA8-4CD2-B463-7DCB31627DB3}",#RMS
		"{E43245BC-D23B-40C4-B2C5-B81236CD1CC3}",#Chain
		"{E3969253-2000-4E33-9AFF-275764BBDEBD}",#StandaloneFront
		"{D2DC5F2A-7006-46EF-8DAE-4E511B1C391E}",#StandaloneRmsOffice
		"{E4D74491-8BB1-4548-A890-3CDC80787E13}" #StandaloneChainOffice
	)

	#always look in 32-bit view
	$regEntry = "HKLM:\SOFTWARE"+$(if ([Environment]::Is64BitOperatingSystem) {"\WOW6432Node"} else {""})+"\Microsoft\Windows\CurrentVersion\Uninstall"

	$vendorName = $null
	foreach($upgradeCode in $productUpgradeCodeGuids) {
		Search-RegistryLocator -Path $regEntry -ValueNameRegex $productUpgradeCodeValueName -ValueDataRegex $upgradeCode | ForEach-Object {
			$regPath = "Registry::"+$_."Key"
			if(Get-ItemProperty -Path $regPath -ErrorAction Ignore){
				$vendorName = Get-ItemProperty -Path $regPath  | select -ExpandProperty "Publisher" 
				break
			}
		}
		if($vendorName){ 
			break 
		}
	}
	
	return $vendorName
}


Write-Host "Starting integration pjsua.exe into RMS"

# Check is binary exist
$pjsuaSrcPath = Join-Path -Path (split-path -parent $PSCommandPath) -ChildPath "pjsua.exe"
if (!(Test-Path -Path $pjsuaSrcPath)) {
	Write-Host "pjsua.exe doesn't exist at $pjsuaSrcPath !" -ForegroundColor Red
	exit -1
}

# Get Vendor name (for rules captions)
$vendorName = (FindVendorName)
if(!$vendorName ) {
	Write-Host "Can't locate any installed RMS component" -ForegroundColor Red
	exit -1
}

# Run 
$res = (Setup-AllComponents "iiko" $vendorName) 
$res = (Setup-AllComponents "Syrve" $vendorName) -or $res

# Check result
if(-not $res){
	Write-Host "Can't locate any installed component for apply settings" -ForegroundColor Red
	exit -1
}
else{
	Write-Host "Components updated" -ForegroundColor Green
	exit 0
}



