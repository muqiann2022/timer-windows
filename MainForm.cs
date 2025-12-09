using System.Media;

namespace TimerApp;

public partial class MainForm : Form
{
    private TimeSpan remainingTime;
    private bool isRunning = false;

    public MainForm()
    {
        InitializeComponent();
        UpdateDisplay();
    }

    private void BtnStart_Click(object sender, EventArgs e)
    {
        if (!isRunning)
        {
            // 从输入框获取时间
            int hours = (int)numHours.Value;
            int minutes = (int)numMinutes.Value;
            int seconds = (int)numSeconds.Value;

            if (hours == 0 && minutes == 0 && seconds == 0)
            {
                MessageBox.Show("请设置倒计时时间！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            remainingTime = new TimeSpan(hours, minutes, seconds);
            isRunning = true;
            timer.Start();
            
            // 禁用输入控件
            SetInputEnabled(false);
            btnStart.Enabled = false;
            btnPause.Enabled = true;
        }
    }

    private void BtnPause_Click(object sender, EventArgs e)
    {
        if (isRunning)
        {
            timer.Stop();
            isRunning = false;
            btnStart.Enabled = true;
            btnPause.Enabled = false;
        }
    }

    private void BtnReset_Click(object sender, EventArgs e)
    {
        timer.Stop();
        isRunning = false;
        remainingTime = TimeSpan.Zero;
        
        // 重置输入框
        numHours.Value = 0;
        numMinutes.Value = 0;
        numSeconds.Value = 0;
        
        // 启用输入控件
        SetInputEnabled(true);
        btnStart.Enabled = true;
        btnPause.Enabled = false;
        
        UpdateDisplay();
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (remainingTime.TotalSeconds > 0)
        {
            remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));
            UpdateDisplay();
        }
        else
        {
            // 倒计时结束
            timer.Stop();
            isRunning = false;
            OnTimerComplete();
        }
    }

    private void UpdateDisplay()
    {
        lblTime.Text = remainingTime.ToString(@"hh\:mm\:ss");
        
        // 更新托盘提示
        if (notifyIcon != null)
        {
            notifyIcon.Text = $"倒计时: {lblTime.Text}";
        }
    }

    private void OnTimerComplete()
    {
        // 播放系统声音
        SystemSounds.Exclamation.Play();
        
        // 如果窗口最小化，恢复窗口
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
        }
        
        // 置顶并激活窗口
        TopMost = true;
        Activate();
        
        // 显示提醒弹窗
        MessageBox.Show("⏰ 时间到！", "倒计时提醒", MessageBoxButtons.OK, MessageBoxIcon.Information);
        
        // 恢复置顶设置
        TopMost = chkTopMost.Checked;
        
        // 启用输入控件
        SetInputEnabled(true);
        btnStart.Enabled = true;
        btnPause.Enabled = false;
    }

    private void SetInputEnabled(bool enabled)
    {
        numHours.Enabled = enabled;
        numMinutes.Enabled = enabled;
        numSeconds.Enabled = enabled;
    }

    private void ChkTopMost_CheckedChanged(object sender, EventArgs e)
    {
        TopMost = chkTopMost.Checked;
    }

    private void MainForm_Resize(object sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            // 最小化到托盘
            Hide();
            ShowInTaskbar = false;
            notifyIcon.Visible = true;
            notifyIcon.ShowBalloonTip(1000, "倒计时", "程序已最小化到系统托盘", ToolTipIcon.Info);
        }
    }

    private void NotifyIcon_DoubleClick(object sender, EventArgs e)
    {
        // 从托盘恢复
        Show();
        WindowState = FormWindowState.Normal;
        ShowInTaskbar = true;
        Activate();
    }

    private void ContextMenuShow_Click(object sender, EventArgs e)
    {
        Show();
        WindowState = FormWindowState.Normal;
        ShowInTaskbar = true;
        Activate();
    }

    private void ContextMenuExit_Click(object sender, EventArgs e)
    {
        notifyIcon.Visible = false;
        Application.Exit();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        notifyIcon.Visible = false;
        base.OnFormClosing(e);
    }
}
