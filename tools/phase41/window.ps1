# .NET's MainWindowHandle can be zero for the hidden test player.
# Only close a Unity window owned by this local diagnostic instance.
function Request-AlderWindowClose([int]$ProcessId,[string]$Build,[string]$Run){
 if($Build -notin 'Watershed','AlderCopy' -or $Run -notmatch '^plain[A-Za-z0-9]+$'){throw 'Test launch required'}
 $root=Split-Path (Split-Path $PSScriptRoot)
 $log=Join-Path $root "evidence\phase41\$Run\player.log"
 $path=Join-Path $root "Builds\Test\Phase41\$Build\Nowhere.exe"
 $instance=Get-CimInstance Win32_Process -Filter "ProcessId=$ProcessId"
 if($instance.ExecutablePath -ne $path -or !$instance.CommandLine.Contains($log) -or $instance.CommandLine.Contains('-nipTrial')){throw 'Not this Test process'}
 if(!('AlderWindow' -as [type])){
 Add-Type -TypeDefinition @"
using System;
using System.Text;
using System.Runtime.InteropServices;
public class AlderWindow{
 delegate bool Next(IntPtr p,IntPtr v);
 [DllImport("user32.dll")] static extern bool EnumWindows(Next f,IntPtr arg);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out uint pid);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr w,StringBuilder t,int size);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool PostMessage(IntPtr w,uint msg,IntPtr a,IntPtr b);
 public static bool Close(uint target){
    bool sent=false;
    EnumWindows(delegate(IntPtr w,IntPtr v){
        uint pid;
        GetWindowThreadProcessId(w,out pid);
        if(pid!=target)return true;
        var name=new StringBuilder(255);
        GetClassName(w,name,255);
        if(name.ToString()=="UnityWndClass")sent=PostMessage(w,0x10,IntPtr.Zero,IntPtr.Zero);
        return !sent;
    },IntPtr.Zero);
    return sent;
 }
}
"@
 }
 return [AlderWindow]::Close($ProcessId)
}