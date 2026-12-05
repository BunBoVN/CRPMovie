# Resave all .cs and .cshtml files under Areas\Identity using UTF-8 with BOM
# Stop running process if present
Get-Process -Name ComputerRazorPages -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1

$root = Join-Path (Get-Location) 'Areas\Identity'
if (-Not (Test-Path $root)) { Write-Host "Path not found: $root"; exit 0 }

$files = Get-ChildItem -Path $root -Recurse -Include '*.cs','*.cshtml' -File
foreach ($f in $files) {
    try {
        $path = $f.FullName
        $content = Get-Content -Raw -LiteralPath $path
        # Write with UTF8 BOM
        [System.IO.File]::WriteAllText($path, $content, (New-Object System.Text.UTF8Encoding $true))
        Write-Host "Saved: $path"
    }
    catch {
        Write-Host "Error saving $path: $_"
    }
}
Write-Host "Done."
