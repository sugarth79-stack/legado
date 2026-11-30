<#
.SYNOPSIS
Compila Legado.Core y Legado.Client.Logic en Release y copia sus DLL (y PDB)
a client/Assets/Plugins/Legado/ para que Unity las use.

.PARAMETER ConfigFile
Ruta opcional a un nuget.config (entornos sin nuget.org).

.EXAMPLE
.\scripts\sync-unity-libs.ps1
#>
[CmdletBinding()]
param(
    [string]$ConfigFile = ''
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
$dest = Join-Path $root 'client/Assets/Plugins/Legado'
$projects = @('Legado.Core', 'Legado.Client.Logic')

$tmp = Join-Path ([System.IO.Path]::GetTempPath()) ([System.IO.Path]::GetRandomFileName())
New-Item -ItemType Directory -Path $tmp -Force | Out-Null
New-Item -ItemType Directory -Path $dest -Force | Out-Null

try {
    foreach ($name in $projects) {
        $out = Join-Path $tmp $name
        $csproj = Join-Path $root "src/$name/$name.csproj"
        Write-Host "== Compilando $name (Release) =="

        $dotnetArgs = @('build', $csproj, '-c', 'Release', '-o', $out, '-nologo', '-v', 'q', '-clp:ErrorsOnly')
        if ($ConfigFile -ne '') {
            $dotnetArgs += @('--configfile', $ConfigFile)
        }
        & dotnet @dotnetArgs
        if ($LASTEXITCODE -ne 0) {
            throw "Fallo la compilacion de $name (codigo $LASTEXITCODE)."
        }

        $dll = Join-Path $out "$name.dll"
        if (-not (Test-Path -LiteralPath $dll)) {
            throw "No se genero $name.dll"
        }
        Copy-Item -LiteralPath $dll -Destination $dest -Force
        Write-Host "Copiado: $name.dll -> $dest"

        $pdb = Join-Path $out "$name.pdb"
        if (Test-Path -LiteralPath $pdb) {
            Copy-Item -LiteralPath $pdb -Destination $dest -Force
            Write-Host "Copiado: $name.pdb -> $dest"
        }
    }
}
finally {
    if (Test-Path -LiteralPath $tmp) {
        Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
    }
}
