using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

internal sealed class BlackScreenForm : Form
{
    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int index);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr insertAfter,
        int x, int y, int cx, int cy, uint flags);

    [DllImport("user32.dll")]
    private static extern bool SetProcessDPIAware();

    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const uint SWP_SHOWWINDOW = 0x0040;

    public BlackScreenForm()
    {
        BackColor = Color.Black;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = new Rectangle(0, 0, GetSystemMetrics(0), GetSystemMetrics(1));
        ShowInTaskbar = true;
        KeyPreview = true;
        Text = "Black Screen";
        Cursor.Hide();
        KeyDown += OnKeyDown;
        MouseDown += OnMouseDown;
        Shown += OnShown;
        FormClosed += delegate { Cursor.Show(); };
    }

    private void OnShown(object sender, EventArgs e)
    {
        // Reapply exact physical pixel dimensions after WinForms has created the window.
        SetWindowPos(Handle, HWND_TOPMOST, 0, 0, GetSystemMetrics(0), GetSystemMetrics(1), SWP_SHOWWINDOW);
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    private void OnMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            Close();
    }

    [STAThread]
    private static void Main()
    {
        // Prevent Windows DPI virtualization from leaving a narrow uncovered strip.
        try { SetProcessDPIAware(); } catch { }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new BlackScreenForm());
    }
}