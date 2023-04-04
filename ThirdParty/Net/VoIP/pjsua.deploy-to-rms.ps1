
# Integration pjsua.exe into RMS:
# - The utility will be copied from the script placement folder to the component folder ($PathToFolder)
# - A new firewall rule for incoming connections will be created for the utility. If the rule already exists - it will be updated.

$script:CanUseComandlets = (Get-Module -Name NetSecurity) -ne $null
$script:DeployExecutableName = "pjsua.exe"

# Copy utility to the specified component's folder and create/update firewall rule
function Deploy-Pjsua([string]$PathToFolder, [string]$RuleName) 
{	
    $targetPath = Join-Path -Path $PathToFolder -ChildPath $DeployExecutableName
    
    Write-Host "Deploy for $targetPath"
    
    if (!(Test-Path -Path $PathToFolder)) {
        throw "Folder $PathToFolder doesn't exist!"
    }
    
    Copy-Item $pjsuaSrcPath $PathToFolder -force
    
    $ruleExists = $false
    
    if($script:CanUseComandlets){
        #windows 8.1+ - NetSecurity 
        $rule = Get-NetFirewallRule -DisplayName $RuleName -ErrorAction SilentlyContinue
        $ruleExists = $rule -ne $null
        
        if ($ruleExists) {
            Set-NetFirewallRule -InputObject $rule -Direction Inbound -Action Allow -Program $targetPath
        }
        else {
            New-NetFirewallRule -DisplayName $RuleName -Direction Inbound -Action Allow -Program $targetPath			
        }
    }
    else{
        #support old (windows 7) PowerShelll versions  - use netsh advfirewall instead *FirewallRule
        netsh advfirewall firewall show rule name="$RuleName" > nil
        $ruleExists = $LASTEXITCODE -eq 0
        
        if ($ruleExists) 
        {
            netsh advfirewall firewall set rule name="$RuleName" new dir=in action=allow program="$targetPath"
        }        
        else 
        {
            netsh advfirewall firewall add rule name="$RuleName" dir=in action=allow program="$targetPath"
        }
        if($LASTEXITCODE -ne 0)
        {
            throw "Failed to create or update firewall rule '$RuleName'."
        }
    }
    
    $msg = if ($ruleExists) 
            { "Firewall rule '$RuleName' updated" } 
            else 
            {"A new firewall rule '$RuleName' created"}
    Write-Host $msg
    return $true
}

# Looking the component's folder from registry entries
function Setup-Component([string]$SoftwareBrandName, [string]$ComponentName, [string]$RuleName) 
{    
    $componentKey =  "HKLM:\SOFTWARE\$SoftwareBrandName\$ComponentName\"
    $reg = if( $env:PROCESSOR_ARCHITEW6432 ) {
            # only in x86-process on x64-system
            if(!($script:pspath)){
                $pspath = Get-ItemProperty HKLM:\SOFTWARE\Microsoft\PowerShell\1\PowerShellEngine -Name ApplicationBase
                $script:pspath = $pspath.ApplicationBase -ireplace "SysWOW64", "SysNative"
            }
            
            "& { Get-ItemProperty -Path $componentKey -ErrorAction SilentlyContinue }" | 
                & $script:pspath\powershell.exe -outputformat xml -command -
        }
        else {
            Get-ItemProperty -Path $componentKey -ErrorAction SilentlyContinue
        }

    if($reg.Installed){
        Write-Host "Detected component at $($reg.Path)"
        try {
            return (Deploy-Pjsua $reg.Path $RuleName)
        }
        catch [Exception]{
            Write-Host $_.Exception.Message -ForegroundColor Red
        }
    }
    return $false
}

# Call back&front setup for specified brand
function Setup-AllComponents($SoftwareBrandName, $VendorName) 
{
    $res = (Setup-Component $SoftwareBrandName "RMS\BackOffice" $VendorName"RMS Office ($DeployExecutableName)")
    $res = (Setup-Component $SoftwareBrandName "Chain\BackOffice" $VendorName"Chain Office ($DeployExecutableName)") -or $res
    $res = (Setup-Component $SoftwareBrandName "RMS\Front" $VendorName"Front ($DeployExecutableName)") -or $res
    return $res
}

function Search-RegistryLocator 
{     
    param( 
        [Parameter(Mandatory = $true, Position=0, ValueFromPipelineByPropertyName = $true)] 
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
                if ( ($Key.GetValueNames() -match $ValueNameRegex | % { $Key.GetValue($_) }) -match $ValueDataRegex) {
                    return [PSCustomObject] @{ 
                            Key = $Key 
                        } 
                }
            } 
    } 
}

#Get vendor name from Bundle Uninstall information
function FindVendorName() 
{	
    #Upgrade codes for product bundles (dev. note: see details in main codebase by 'Resto.Common.Deployment.WixBundleDeployment.ProductUpgradeCodeGuid')
    $productUpgradeCodeValueName = "BundleUpgradeCode"
    $productUpgradeCodeGuids = @(
        "{0A03243D-AAA8-4CD2-B463-7DCB31627DB3}",#RMS
        "{E43245BC-D23B-40C4-B2C5-B81236CD1CC3}",#Chain
        "{E3969253-2000-4E33-9AFF-275764BBDEBD}",#StandaloneFront
        "{D2DC5F2A-7006-46EF-8DAE-4E511B1C391E}",#StandaloneRmsOffice
        "{E4D74491-8BB1-4548-A890-3CDC80787E13}" #StandaloneChainOffice
    )

    #always look in 32-bit view
    $regX86Subkey = if(Test-Path HKLM:\SOFTWARE\Wow6432Node\) {"\Wow6432Node"} else {""}
    $regEntry = "HKLM:\SOFTWARE$regX86Subkey\Microsoft\Windows\CurrentVersion\Uninstall"

    $vendorName = $null
    foreach($upgradeCode in $productUpgradeCodeGuids) {
        Search-RegistryLocator -Path $regEntry -ValueNameRegex $productUpgradeCodeValueName -ValueDataRegex $upgradeCode | 
            ForEach-Object {			            
                $vendorName = Get-ItemProperty -Path Registry::$($_.Key)  | select -ExpandProperty "Publisher"
                if($vendorName){				 
                    break
                }
        }
        if($vendorName){ 
            break 
        }
    }
    
    return $vendorName
}

function Test-Admin 
{
    $currentUser = New-Object Security.Principal.WindowsPrincipal $([Security.Principal.WindowsIdentity]::GetCurrent())
    $currentUser.IsInRole([Security.Principal.WindowsBuiltinRole]::Administrator)
}

# If we are in a non-admin execution. Execute this script as admin
if (!(Test-Admin))  {
    Write-Host "There are not enough rights to execute the script.`nYou should execute this script in elevated powershell session (Run as Administrator)." -ForegroundColor Red
    exit -1
}

Write-Host "Starting integration $DeployExecutableName into RMS"

# Check is binary exist
$pjsuaSrcPath = Join-Path -Path (split-path -parent $MyInvocation.MyCommand.Path) -ChildPath "$DeployExecutableName"
if (!(Test-Path -Path $pjsuaSrcPath)) {
    Write-Host "$DeployExecutableName doesn't exist at $pjsuaSrcPath !" -ForegroundColor Red
    exit -1
}

# Get Vendor name (for rules captions)
$vendorName = (FindVendorName)
if(!$vendorName ) {
    Write-Warning "Can't locate any installed RMS component"
    exit -1
}

# Run 
$res = (Setup-AllComponents "iiko" $vendorName) 
$res = (Setup-AllComponents "Syrve" $vendorName) -or $res

# Check result
if(-not $res){
    Write-Warning "Can't locate any installed component for apply settings"
    exit -1
}
else{
    Write-Host "$DeployExecutableName was successfully deployed in detected RMS component(-s)" -ForegroundColor Green
    exit 0
}