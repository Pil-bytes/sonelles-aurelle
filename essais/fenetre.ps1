# Lance la vraie fenetre, lui envoie de vraies touches et photographie uniquement cette fenetre.
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
public class W { [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l); [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h,IntPtr dc,uint f); [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h,out R r); [DllImport("user32.dll")] public static extern bool SetProcessDPIAware(); public struct R{public int a,b,c,d;} }
"@
[void][W]::SetProcessDPIAware(); $d=Split-Path $MyInvocation.MyCommand.Path; New-Item -ItemType Directory -Force "$d\fen" | Out-Null; $sv="$d\fen\partie.txt"; Remove-Item "$sv*" -ErrorAction SilentlyContinue
function Open-Game { $script:p=Start-Process "$d\..\SonellesAurelle.exe" -ArgumentList "--fond","--sauvegarde","`"$sv`"" -PassThru; Start-Sleep 3; $script:p.Refresh(); $script:h=$script:p.MainWindowHandle }
function Send-Key($k,$ms=50){ [void][W]::PostMessage($h,0x100,[IntPtr]$k,[IntPtr]1); Start-Sleep -Milliseconds $ms; [void][W]::PostMessage($h,0x101,[IntPtr]$k,[IntPtr]3221225473); Start-Sleep -Milliseconds 160 }
function Save-Shot($n){ $r=New-Object W+R; [void][W]::GetWindowRect($h,[ref]$r); $b=New-Object Drawing.Bitmap ($r.c-$r.a),($r.d-$r.b); $g=[Drawing.Graphics]::FromImage($b); $dc=$g.GetHdc(); [void][W]::PrintWindow($h,$dc,2); $g.ReleaseHdc($dc); $b.Save("$d\fen\$n.png"); $script:p.Refresh(); "$n $($b.Width)x$($b.Height) : $($script:p.MainWindowTitle)" }
Open-Game; Save-Shot '1-titre'; Send-Key 13; Start-Sleep -Milliseconds 300; for($i=0;$i -lt 4;$i++){ Send-Key 8 }; Send-Key 76; Send-Key 79; Send-Key 85; Send-Key 39; Save-Shot '2-nom'; Send-Key 13; Start-Sleep 1
for($i=0;$i -lt 5;$i++){ Start-Sleep -Milliseconds 700; Send-Key 13 }; Start-Sleep 1; Send-Key 81 500; Send-Key 40 300; Start-Sleep 3; Save-Shot '3-monde'
Send-Key 122; Start-Sleep 3; Save-Shot '4-plein'; Send-Key 122; Start-Sleep 1; Save-Shot '5-retour'
$c0=$p.TotalProcessorTime.TotalSeconds; Start-Sleep 3; $p.Refresh(); "processeur: $([math]::Round(($p.TotalProcessorTime.TotalSeconds-$c0)/3*100)) % d'un coeur, memoire $([math]::Round($p.WorkingSet64/1MB)) Mo"
[void]$p.CloseMainWindow(); [void]$p.WaitForExit(5000); "ferme: $($p.HasExited) code $($p.ExitCode) ; sauvegarde sans Sonelle : $(Test-Path $sv)"
