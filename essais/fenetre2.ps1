# Lance la vraie fenetre, lui envoie de vraies touches et photographie uniquement cette fenetre.
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
public class W { [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l); [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h,IntPtr dc,uint f); [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h,out R r); [DllImport("user32.dll")] public static extern bool SetProcessDPIAware(); public struct R{public int a,b,c,d;} }
"@
[void][W]::SetProcessDPIAware(); $d=Split-Path $MyInvocation.MyCommand.Path; New-Item -ItemType Directory -Force "$d\fen" | Out-Null; $sv="$d\fen\avancee.txt"
function Open-Game { $script:p=Start-Process "$d\..\SonellesAurelle.exe" -ArgumentList "--fond","--sauvegarde","`"$sv`"" -PassThru; $t0=Get-Date; do { Start-Sleep -Milliseconds 100; $script:p.Refresh(); $script:h=$script:p.MainWindowHandle } while ($script:h -eq 0 -and ((Get-Date)-$t0).TotalSeconds -lt 25); "fenetre ouverte en $([int]((Get-Date)-$t0).TotalMilliseconds) ms"; Start-Sleep 3 }
function Send-Key($k,$ms=50){ [void][W]::PostMessage($h,0x100,[IntPtr]$k,[IntPtr]1); Start-Sleep -Milliseconds $ms; [void][W]::PostMessage($h,0x101,[IntPtr]$k,[IntPtr]3221225473); Start-Sleep -Milliseconds 160 }
function Save-Shot($n){ $r=New-Object W+R; [void][W]::GetWindowRect($h,[ref]$r); $b=New-Object Drawing.Bitmap ($r.c-$r.a),($r.d-$r.b); $g=[Drawing.Graphics]::FromImage($b); $dc=$g.GetHdc(); [void][W]::PrintWindow($h,$dc,2); $g.ReleaseHdc($dc); $b.Save("$d\fen\$n.png"); $script:p.Refresh(); "$n $($b.Width)x$($b.Height) : $($script:p.MainWindowTitle)" }
$avant=Get-Content $sv -Encoding UTF8; Open-Game; Save-Shot 'r1-titre'; Send-Key 13; Start-Sleep 2; Save-Shot 'r2-reprise'
Send-Key 27; Send-Key 13; Start-Sleep 1; Save-Shot 'r3-equipe'; Send-Key 27; Send-Key 40; Send-Key 13; Start-Sleep 2; Save-Shot 'r4-carnet'; Send-Key 27; Send-Key 27
for($i=0;$i -lt 14 ;$i++){ Send-Key @(37,40,39,38)[[math]::Floor($i/3)%4] 900 }; Save-Shot 'r5-marche'; [void]$p.CloseMainWindow(); [void]$p.WaitForExit(5000); $apres=Get-Content $sv -Encoding UTF8; "code $($p.ExitCode), lignes changees : $((Compare-Object $avant $apres | Measure-Object).Count)"; ($apres | Select-String '^(nom|lieu|equipe)=') -join ' ; '
