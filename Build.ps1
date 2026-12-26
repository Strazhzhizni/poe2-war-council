$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$version='1.0.2903.40'
$package="microsoft.web.webview2.$version"
$cache=Join-Path $env:TEMP ([guid]::NewGuid().ToString())
New-Item -ItemType Directory -Path $cache | Out-Null
Invoke-WebRequest -UseBasicParsing "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/$package.nupkg" -OutFile "$cache\sdk.zip"
Expand-Archive "$cache\sdk.zip" "$cache\sdk"
New-Item -ItemType Directory -Force -Path bin | Out-Null
foreach($name in 'Core','WinForms'){
 Copy-Item "$cache\sdk\lib\net462\Microsoft.Web.WebView2.$name.dll" bin
}
Copy-Item "$cache\sdk\runtimes\win-x64\native\WebView2Loader.dll" bin
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /out:bin\WarCouncil.exe /reference:bin\Microsoft.Web.WebView2.Core.dll /reference:bin\Microsoft.Web.WebView2.WinForms.dll Army.cs
if($LASTEXITCODE){throw 'Build failed'}
