using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Forms;

sealed class Dashboard : Form
{
    delegate IntPtr MouseProc(int code, IntPtr message, IntPtr data);
    [DllImport("user32.dll", SetLastError=true)]
    static extern IntPtr SetWindowsHookEx(int id, MouseProc proc, IntPtr module, uint thread);
    [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string name);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hook,int code,IntPtr message,IntPtr data);

    readonly ClickFilter filter = new ClickFilter();
    readonly NotifyIcon tray = new NotifyIcon();
    readonly MouseProc callback;
    readonly string settings = Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData), "ClickFix", "delay.txt");
    IntPtr hook;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

    IntPtr OnMouse(int code, IntPtr message, IntPtr data)
    {
        long m = message.ToInt64();
        // WH_MOUSE_LL, physical left button messages only. Skip injected input.
        if (code == 0 && (m == 0x201 || m == 0x202) && (Marshal.ReadInt32(data,12) & 1) == 0
            && filter.Block(m == 0x201, unchecked((uint)Marshal.ReadInt32(data,16)),
                Marshal.ReadInt32(data), Marshal.ReadInt32(data,4)))
            return (IntPtr)1;
        return CallNextHookEx(hook,code,message,data);
    }

    Label Caption(string text,int x,int y,int width,int size)
    {
        var label = new Label { Text=text, Bounds=new Rectangle(x,y,width,42),
            Font=new Font("Segoe UI",size,size>=13 ? FontStyle.Bold : FontStyle.Regular) };
        Controls.Add(label);
        return label;
    }

    void RestoreWindow()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    public Dashboard()
    {
        callback = OnMouse;
        Text = "ClickFix";
        Font = new Font("Segoe UI",10);
        AutoScaleDimensions = new SizeF(96,96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(440,360);
        BackColor = Color.FromArgb(245,248,252);
        ForeColor = Color.FromArgb(24,45,68);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        Icon = SystemIcons.Application;
        Caption("ClickFix",24,16,210,21);
        var toggle = new Button { Bounds=new Rectangle(272,20,144,36),
            FlatStyle=FlatStyle.Flat, ForeColor=Color.White };
        Controls.Add(toggle);
        var state = Caption("",26,62,390,10);
        Action refresh = delegate {
            toggle.Text = filter.Enabled ? "Pause" : "Enable filter";
            toggle.BackColor = filter.Enabled ? Color.Teal : Color.SlateGray;
            state.Text = filter.Enabled ? "●  Left-click filter active" : "○  Paused";
            tray.Text = "ClickFix  •  " + (filter.Enabled ? filter.Delay + " ms" : "Paused");
        };
        toggle.Click += delegate { filter.Enabled = !filter.Enabled; refresh(); };
        try {
            int value;
            string source = File.Exists(settings) ? settings : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MouseFix", "delay.txt");
            if (File.Exists(source) && int.TryParse(File.ReadAllText(source),out value)
                && value>=10 && value<=250) filter.Delay=value;
        } catch (IOException) {} catch (UnauthorizedAccessException) {}
        Caption("Debounce time (ms)",26,110,235,13);
        var delay = new NumericUpDown { Minimum=10, Maximum=250, Increment=5,
            Value=filter.Delay, Bounds=new Rectangle(312,111,100,32), Font=new Font("Segoe UI",12) };
        Controls.Add(delay);
        var hint = Caption("If double-clicks are missed, lower the time by 5 ms.",26,154,390,10);
        delay.ValueChanged += delegate {
            filter.Delay=(int)delay.Value;
            refresh();
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(settings));
                File.WriteAllText(settings,filter.Delay.ToString());
                hint.Text="Debounce time saved.";
            } catch (Exception ex) {
                if (!(ex is IOException || ex is UnauthorizedAccessException)) throw;
                hint.Text="Could not save. This setting applies only to this session.";
            }
        };
        var stats=Caption("",26,204,390,13);
        timer.Interval=250;
        timer.Tick += delegate { stats.Text="Clicks blocked this session    " + filter.Blocked; };
        var test=new Button { Text="Test clicks   ·   0", Bounds=new Rectangle(26,254,386,44) };
        int clicks=0;
        test.Click += delegate { test.Text="Clicks registered   ·   " + (++clicks); };
        Controls.Add(test);
        Caption("Minimize to the system tray. Click × to exit.",26,314,400,9);
        Resize += delegate { if (WindowState==FormWindowState.Minimized) Hide(); };
        tray.Icon=Icon;
        tray.DoubleClick += delegate { RestoreWindow(); };
        var menu=new ContextMenuStrip();
        menu.Items.Add("Open ClickFix",null,delegate { RestoreWindow(); });
        menu.Items.Add("Exit",null,delegate { Close(); });
        tray.ContextMenuStrip=menu;
        refresh();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        hook=SetWindowsHookEx(14,callback,GetModuleHandle(null),0);
        if (hook==IntPtr.Zero) {
            MessageBox.Show("Could not enable the filter. Windows error " + Marshal.GetLastWin32Error());
            Close();
            return;
        }
        tray.Visible=true;
        timer.Start();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (hook!=IntPtr.Zero) UnhookWindowsHookEx(hook);
        timer.Dispose();
        tray.Dispose();
        base.OnFormClosed(e);
    }

    [STAThread] static void Main()
    {
        Application.EnableVisualStyles();
        bool first;
        using (var mutex=new Mutex(true,@"Local\ClickFix.Dashboard",out first))
        {
            if (!first) { MessageBox.Show("ClickFix is already running. Open it from the system tray."); return; }
            foreach (var name in new[]{"MouseFix","MouseFix40","MouseFix100"})
                if (System.Diagnostics.Process.GetProcessesByName(name).Length>0) {
                    MessageBox.Show("Exit " + name + " from the system tray, then reopen ClickFix.");
                    return;
                }
            Application.Run(new Dashboard());
        }
    }
}
