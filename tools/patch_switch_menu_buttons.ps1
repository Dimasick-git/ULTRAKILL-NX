param(
    [Parameter(Mandatory=$true)][string]$UnityEditor,
    [Parameter(Mandatory=$true)][string]$InputAssembly,
    [Parameter(Mandatory=$true)][string]$OutputAssembly,
    [Parameter(Mandatory=$true)][string[]]$Dependencies
)
$ErrorActionPreference='Stop'
if ($PSVersionTable.PSEdition -ne 'Desktop') { throw 'Run with Windows PowerShell 5.1.' }
$inputPath=(Resolve-Path -LiteralPath $InputAssembly).Path
$outputPath=[IO.Path]::GetFullPath($OutputAssembly)
if ($inputPath -eq $outputPath) { throw 'Write to a separate output assembly.' }
$data=Join-Path (Split-Path -Parent (Resolve-Path -LiteralPath $UnityEditor).Path) 'Data'
$cecil=Join-Path $data 'Managed\Unity.Cecil.dll'
[void][Reflection.Assembly]::LoadFrom($cecil)
Add-Type -Path (Join-Path $PSScriptRoot 'SwitchMenuButtons.cs') -ReferencedAssemblies $cecil,'System.Core'
$search=@($Dependencies | ForEach-Object { (Resolve-Path -LiteralPath $_).Path })
$search+=Join-Path $data 'Managed\UnityEngine'
$search+=Join-Path $data 'MonoBleedingEdge\lib\mono\4.5'
[SwitchMenuButtons]::Apply($inputPath,$outputPath,($search -join ';'))
