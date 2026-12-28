using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

// keyinject: 向 Star Citizen 窗口注入一次物理按键（SendInput + 扫描码 + 前台校验）
// 用法: keyinject.exe <vkHex> [holdMs] [--wait <ms>] [--force]
// 输出: 单行 JSON  {ok,vk,scan,holdMs,focused,sent,fgProc,fgTitle,err}
// 退出码: 0 成功 / 2 游戏不在前台（未发送）/ 3 发送失败 / 4 参数错误
class Program
{
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("user32.dll", SetLastError = true)] static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
    [DllImport("user32.dll")] static extern uint MapVirtualKey(uint uCode, uint uMapType);

    [StructLayout(LayoutKind.Sequential)] struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)] struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Explicit)] struct INPUTUNION { [FieldOffset(0)] public MOUSEINPUT mi; [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)] struct INPUT { public uint type; public INPUTUNION u; }

    const uint KEYEVENTF_KEYUP = 0x0002;
    const uint KEYEVENTF_SCANCODE = 0x0008;
    const uint KEYEVENTF_EXTENDEDKEY = 0x0001;

    static string J(string s)
    {
        if (s == null) return "";
        var sb = new StringBuilder();
        foreach (char c in s)
        {
            if (c == '"' || c == '\\') sb.Append('\\').Append(c);
            else if (c == '\n') sb.Append("\\n");
            else if (c == '\r') sb.Append("\\r");
            else if (c == '\t') sb.Append("\\t");
            else if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
            else sb.Append(c);
        }
        return sb.ToString();
    }

    static bool IsExtended(ushort vk)
    {
        // 方向键 / 编辑键 / 小键盘除号 / 右 Ctrl / 右 Alt / Win 键 等需要扩展键标志
        switch (vk)
        {
            case 0x21: case 0x22: case 0x23: case 0x24: case 0x25: case 0x26: case 0x27: case 0x28:
            case 0x2D: case 0x2E: case 0x90: case 0xA3: case 0xA5: case 0x5B: case 0x5C:
                return true;
        }
        return false;
    }

    static bool CheckFocus(out string proc, out string title)
    {
        IntPtr h = GetForegroundWindow();
        var sb = new StringBuilder(256);
        if (h != IntPtr.Zero) GetWindowText(h, sb, 256);
        title = sb.ToString();
        proc = "?";
        try
        {
            uint pid;
            GetWindowThreadProcessId(h, out pid);
            if (pid != 0) proc = Process.GetProcessById((int)pid).ProcessName;
        }
        catch { }
        return string.Equals(proc, "StarCitizen", StringComparison.OrdinalIgnoreCase);
    }

    static bool SendKey(ushort vk, bool down, out ushort scan, out int err)
    {
        scan = (ushort)MapVirtualKey(vk, 0);
        if (scan == 0) { err = 87; return false; }
        uint flags = KEYEVENTF_SCANCODE | (IsExtended(vk) ? KEYEVENTF_EXTENDEDKEY : 0u) | (down ? 0u : KEYEVENTF_KEYUP);
        var inp = new INPUT();
        inp.type = 1;
        inp.u.ki.wVk = 0;
        inp.u.ki.wScan = scan;
        inp.u.ki.dwFlags = flags;
        inp.u.ki.time = 0;
        inp.u.ki.dwExtraInfo = IntPtr.Zero;
        uint r = SendInput(1, new[] { inp }, Marshal.SizeOf(typeof(INPUT)));
        err = r == 1 ? 0 : Marshal.GetLastWin32Error();
        return r == 1;
    }

    static int Emit(bool ok, string vk, string scan, int holdMs, bool focused, bool sent, string fgProc, string fgTitle, string err, int code)
    {
        Console.WriteLine("{\"ok\":" + (ok ? "true" : "false")
            + ",\"vk\":\"" + vk + "\",\"scan\":\"" + scan + "\",\"holdMs\":" + holdMs
            + ",\"focused\":" + (focused ? "true" : "false")
            + ",\"sent\":" + (sent ? "true" : "false")
            + ",\"fgProc\":\"" + J(fgProc) + "\",\"fgTitle\":\"" + J(fgTitle)
            + "\",\"err\":\"" + J(err) + "\"}");
        return code;
    }

    static int Main(string[] args)
    {
        try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }

        string vkArg = null;
        int holdMs = 70, waitMs = 0;
        bool force = false;
        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            if (a == "--force") { force = true; continue; }
            if (a == "--wait" && i + 1 < args.Length) { int.TryParse(args[++i], out waitMs); continue; }
            if (a == "--hold" && i + 1 < args.Length) { int.TryParse(args[++i], out holdMs); continue; }
            if (a == "--help" || a == "-h") { Console.WriteLine("usage: keyinject <vkHex> [holdMs] [--wait <ms>] [--force]"); return 0; }
            if (vkArg == null) { vkArg = a; continue; }
            int.TryParse(a, out holdMs);
        }

        int vkNum = -1;
        if (vkArg != null)
        {
            string s = vkArg.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s.Substring(2);
            int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out vkNum);
        }
        if (vkNum < 1 || vkNum > 254)
            return Emit(false, "?", "?", 0, false, false, "", "", "bad vk argument", 4);
        ushort vk = (ushort)vkNum;
        if (holdMs < 30) holdMs = 30;
        if (holdMs > 3000) holdMs = 3000;

        if (waitMs > 0) Thread.Sleep(waitMs);

        string fgProc, fgTitle;
        bool focused = CheckFocus(out fgProc, out fgTitle);
        ushort scan0 = (ushort)MapVirtualKey(vk, 0);

        if (!focused && !force)
            return Emit(false, "0x" + vk.ToString("X2"), "0x" + scan0.ToString("X2"), holdMs, false, false, fgProc, fgTitle, "game window not focused", 2);

        ushort scan1; int err;
        if (!SendKey(vk, true, out scan1, out err))
            return Emit(false, "0x" + vk.ToString("X2"), "0x" + scan1.ToString("X2"), holdMs, focused, false, fgProc, fgTitle, "SendInput down failed (winerr " + err + ")", 3);
        Thread.Sleep(holdMs);
        if (!SendKey(vk, false, out scan1, out err))
            return Emit(false, "0x" + vk.ToString("X2"), "0x" + scan1.ToString("X2"), holdMs, focused, false, fgProc, fgTitle, "SendInput up failed (winerr " + err + ")", 3);

        return Emit(true, "0x" + vk.ToString("X2"), "0x" + scan1.ToString("X2"), holdMs, focused, true, fgProc, fgTitle, "", 0);
    }
}
