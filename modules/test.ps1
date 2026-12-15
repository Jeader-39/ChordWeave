$ErrorActionPreference = 'Stop'
$cc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$source = Join-Path $PSScriptRoot 'TextJoin.cs'
$vault = Join-Path $PSScriptRoot 'KeyVault.cs'
$temp = Join-Path ([IO.Path]::GetTempPath()) ("ChordWeaveModules-" + [guid]::NewGuid() + ".dll")
try {
  & $cc /nologo /target:library /r:System.Security.dll /r:System.Web.Extensions.dll "/out:$temp" $vault $source
  if ($LASTEXITCODE) { throw 'Compilation failed' }
  $type = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($temp)).GetType('TextJoin')
  if ($type::Merge('Segment overlap','overlap final') -ne 'Segment overlap final') { throw 'TextJoin' }
  Write-Output 'C# modules compile and merge PASS'
} finally {
  if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp }
}
