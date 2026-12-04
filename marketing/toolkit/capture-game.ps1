# Captures ONLY the museum game window, and only if it is the foreground window.
param([string]$Name='shot',[string]$Out='C:\Sticker\marketing\references\captures')
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System; using System.Runtime.InteropServices;
public class W { [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
 [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h,out RECT r);
 [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h,ref POINT p);
 public struct RECT{public int L,T,R,B;} public struct POINT{public int X,Y;} }
'@
$h=[W]::GetForegroundWindow(); $pid2=0; [void][W]::GetWindowThreadProcessId($h,[ref]$pid2)
$p=Get-Process -Id $pid2 -ErrorAction SilentlyContinue
if(-not $p -or $p.ProcessName -notlike 'bulgaria museum*'){ "SKIPPED: foreground is '$($p.ProcessName)', not the game"; exit 2 }
$r=New-Object W+RECT; [void][W]::GetClientRect($h,[ref]$r); $pt=New-Object W+POINT; [void][W]::ClientToScreen($h,[ref]$pt)
$w=$r.R-$r.L; $ht=$r.B-$r.T
$b=New-Object System.Drawing.Bitmap $w,$ht; $g=[System.Drawing.Graphics]::FromImage($b)
$g.CopyFromScreen($pt.X,$pt.Y,0,0,(New-Object System.Drawing.Size $w,$ht))
$f=Join-Path $Out ("{0}-{1}.png" -f $Name,(Get-Date -Format 'HHmmss')); $b.Save($f); "$f ${w}x${ht}"
