$ErrorActionPreference = "Stop"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    throw "csc.exe not found at $csc"
}

$winDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Split-Path -Parent $winDir

# 1. Build CatPreview.exe
& $csc /nologo /target:exe /optimize+ "/out:$winDir\CatPreview.exe" "$winDir\CatPreview.cs" "$winDir\CatEngine.cs" /r:System.Drawing.dll
if ($LASTEXITCODE -ne 0) { throw "CatPreview build failed" }

# 2. Generate crisp CatCursor.ico from CatEngine's logo renderer
$icoHelper = "$env:TEMP\CatIcoGen.exe"
$icoSrc = @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
namespace CatCursorWin {
    public static class IcoGen {
        public static void Main(string[] args) {
            int[] sizes = new[] { 16, 32, 48, 64 };
            using (var fs = new FileStream(args[0], FileMode.Create))
            using (var bw = new BinaryWriter(fs)) {
                bw.Write((short)0);
                bw.Write((short)1);
                bw.Write((short)sizes.Length);
                var pngs = new byte[sizes.Length][];
                for (int i = 0; i < sizes.Length; i++) {
                    using (var bmp = CatRenderer.CreateCatLogoBitmap(sizes[i]))
                    using (var ms = new MemoryStream()) {
                        bmp.Save(ms, ImageFormat.Png);
                        pngs[i] = ms.ToArray();
                    }
                }
                int offset = 6 + sizes.Length * 16;
                for (int i = 0; i < sizes.Length; i++) {
                    bw.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                    bw.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                    bw.Write((byte)0);
                    bw.Write((byte)0);
                    bw.Write((short)1);
                    bw.Write((short)32);
                    bw.Write(pngs[i].Length);
                    bw.Write(offset);
                    offset += pngs[i].Length;
                }
                for (int i = 0; i < sizes.Length; i++) bw.Write(pngs[i]);
            }
        }
    }
}
"@
$icoSrcPath = "$env:TEMP\CatIcoGen.cs"
Set-Content -Path $icoSrcPath -Value $icoSrc -Encoding UTF8
& $csc /nologo /target:exe /optimize+ "/out:$icoHelper" $icoSrcPath "$winDir\CatEngine.cs" /r:System.Drawing.dll
if ($LASTEXITCODE -ne 0) { throw "IcoGen build failed" }
& $icoHelper "$winDir\CatCursor.ico"
Remove-Item $icoSrcPath, $icoHelper -ErrorAction SilentlyContinue

# 3. Build CatCursor.exe (Windows GUI + Tray + Live Mouse Cursor Replacement)
& $csc /nologo /target:winexe /optimize+ "/win32icon:$winDir\CatCursor.ico" "/out:$winDir\CatCursor.exe" "$winDir\CatCursorApp.cs" "$winDir\CatEngine.cs" /r:System.dll,System.Drawing.dll,System.Windows.Forms.dll
if ($LASTEXITCODE -ne 0) { throw "CatCursor.exe build failed" }

# Copy CatCursor.exe to workspace root too for immediate convenience
Copy-Item "$winDir\CatCursor.exe" "$rootDir\CatCursor.exe" -Force
Write-Host "Built successfully:"
Get-Item "$winDir\CatCursor.exe", "$rootDir\CatCursor.exe", "$winDir\CatPreview.exe" | Select-Object FullName, Length
