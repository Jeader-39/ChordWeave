param([switch]$Test)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$ui=(Get-Content shell.html -Encoding UTF8 -Raw).Replace('/*STYLE*/',(Get-Content styles.css -Encoding UTF8 -Raw))
$scripts=@('bridge.js','sharing.js','personal.js','feedback.js','preferences.js','workspace.js','ranking.js','registry.js','models.js','abilities.js','review.js','arrange.js','art.js','tools.js','desk84.js','effort.js','melody.js','team.js','tasks.js','app.js') | ForEach-Object {Get-Content $_ -Raw -Encoding UTF8}
$ui.Replace('/*SCRIPT*/',($scripts -join [Environment]::NewLine)) | Set-Content index.html -Encoding UTF8
$cc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$sdk='sdk'
if(!(Test-Path "$sdk\lib\net462\Microsoft.Web.WebView2.Core.dll")){
 $version='1.0.3405.78'
 Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -OutFile sdk.zip
 if((Get-FileHash sdk.zip).Hash -ne 'D035807B2AABA871E8C014759626F566E96934E6CE6F0587056EE81D5228C373'){throw 'Unexpected SDK hash'}
 Expand-Archive sdk.zip sdk -Force
}
$dest=if($Test){'check'}else{'release'}
New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item codex-acp.mjs,ACP-LICENSE.txt,feedback-email.txt $dest -Force
Copy-Item "$sdk\lib\net462\Microsoft.Web.WebView2.Core.dll","$sdk\lib\net462\Microsoft.Web.WebView2.WinForms.dll","$sdk\runtimes\win-x64\native\WebView2Loader.dll","$sdk\LICENSE.txt","$sdk\NOTICE.txt","THIRD-PARTY.md" $dest -Force
$wpf="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\WPF"
$opts=@('/r:System.IO.Compression.FileSystem.dll','/r:System.IO.Compression.dll','/r:System.Xml.Linq.dll',"/r:$wpf\UIAutomationClient.dll","/r:$wpf\UIAutomationTypes.dll","/r:$wpf\WindowsBase.dll",'/resource:word.bin,word','/resource:sheet.bin,sheet','/resource:slides.bin,slides','/nologo','/platform:x64','/optimize+','/r:System.Security.dll','/r:System.Drawing.dll','/r:System.Web.Extensions.dll','/r:System.Windows.Forms.dll','/r:Microsoft.CSharp.dll',"/r:$dest\Microsoft.Web.WebView2.Core.dll","/r:$dest\Microsoft.Web.WebView2.WinForms.dll",'/resource:index.html,app','/win32icon:chord.ico','/win32manifest:app.manifest')
if($Test){& $cc @opts /define:TEST /target:exe /out:check\Check.exe App.cs Imports.cs Melody.cs Context.cs Skills.cs Feedback.cs Acp.cs AcpTools.cs Canvas.cs Art.cs Builtin.cs Office.cs Browser.cs Desktop.cs CliTurns.cs Mcp.cs Output.cs Extras.cs CodexSession.cs Clients.cs KeyVault.cs Providers.cs Window.cs Tests.cs}
else{& $cc @opts /target:winexe /out:release\ChordWeave.exe App.cs Imports.cs Melody.cs Context.cs Skills.cs Feedback.cs Acp.cs AcpTools.cs Canvas.cs Art.cs Builtin.cs Office.cs Browser.cs Desktop.cs CliTurns.cs Mcp.cs Output.cs Extras.cs CodexSession.cs Clients.cs KeyVault.cs Providers.cs Window.cs}
if($LASTEXITCODE){throw 'Compilation failed'}

