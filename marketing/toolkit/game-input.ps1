# Click / key inside the museum game window only (aborts if the game is not foreground).
param([string]$Action='click',[int]$X=0,[int]$Y=0,[string]$Keys='',[int]$HoldMs=0)
Add-Type -AssemblyName System.Windows.Forms
Add-Type @'
using System; using System.Runtime.InteropServices;
public class G { [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
 [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h,ref POINT p);
 [DllImport("user32.dll")] public static extern bool SetCursorPos(int x,int y);
 [DllImport("user32.dll")] public static extern void mouse_event(uint f,int x,int y,uint d,int e);
 public struct POINT{public int X,Y;} }
'@
$h=[G]::GetForegroundWindow(); $q=0; [void][G]::GetWindowThreadProcessId($h,[ref]$q)
$p=Get-Process -Id $q -ErrorAction SilentlyContinue
if(-not $p -or $p.ProcessName -notlike 'bulgaria museum*'){ "ABORTED: foreground is '$($p.ProcessName)'"; exit 2 }
if($Action -eq 'click'){ $pt=New-Object G+POINT; [void][G]::ClientToScreen($h,[ref]$pt); [void][G]::SetCursorPos($pt.X+$X,$pt.Y+$Y); Start-Sleep -Milliseconds 150; [G]::mouse_event(2,0,0,0,0); Start-Sleep -Milliseconds 80; [G]::mouse_event(4,0,0,0,0); "clicked $X,$Y" }
elseif($Action -eq 'keys'){ [System.Windows.Forms.SendKeys]::SendWait($Keys); "sent $Keys" }
