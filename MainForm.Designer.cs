namespace TimerApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    
    // 控件声明
    private System.Windows.Forms.Timer timer;
    private NotifyIcon notifyIcon;
    private ContextMenuStrip contextMenu;
    private ToolStripMenuItem menuShow;
    private ToolStripMenuItem menuExit;
    
    private Label lblHours;
    private Label lblMinutes;
    private Label lblSeconds;
    private NumericUpDown numHours;
    private NumericUpDown numMinutes;
    private NumericUpDown numSeconds;
    private Label lblTime;
    private Button btnStart;
    private Button btnPause;
    private Button btnReset;
    private CheckBox chkTopMost;
    private Panel panelInput;
    private Panel panelDisplay;
    private Panel panelButtons;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        
        // 主窗口设置
        SuspendLayout();
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(350, 280);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "⏱ 倒计时";
        Font = new Font("Microsoft YaHei UI", 9F);
        BackColor = Color.FromArgb(245, 245, 250);
        Resize += MainForm_Resize;

        // 计时器
        timer = new System.Windows.Forms.Timer(components);
        timer.Interval = 1000;
        timer.Tick += Timer_Tick;

        // 系统托盘图标
        notifyIcon = new NotifyIcon(components);
        notifyIcon.Text = "倒计时";
        notifyIcon.Visible = false;
        notifyIcon.DoubleClick += NotifyIcon_DoubleClick;
        
        // 尝试使用应用图标，否则使用系统默认
        try
        {
            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "icon.ico");
            if (File.Exists(iconPath))
            {
                Icon = new Icon(iconPath);
                notifyIcon.Icon = Icon;
            }
            else
            {
                notifyIcon.Icon = SystemIcons.Application;
            }
        }
        catch
        {
            notifyIcon.Icon = SystemIcons.Application;
        }

        // 右键菜单
        contextMenu = new ContextMenuStrip(components);
        menuShow = new ToolStripMenuItem("显示窗口");
        menuShow.Click += ContextMenuShow_Click;
        menuExit = new ToolStripMenuItem("退出");
        menuExit.Click += ContextMenuExit_Click;
        contextMenu.Items.AddRange(new ToolStripItem[] { menuShow, new ToolStripSeparator(), menuExit });
        notifyIcon.ContextMenuStrip = contextMenu;

        // 输入面板
        panelInput = new Panel();
        panelInput.Location = new Point(20, 20);
        panelInput.Size = new Size(310, 50);

        // 时
        lblHours = new Label();
        lblHours.Text = "时:";
        lblHours.Location = new Point(10, 15);
        lblHours.AutoSize = true;
        
        numHours = new NumericUpDown();
        numHours.Location = new Point(35, 12);
        numHours.Size = new Size(60, 25);
        numHours.Maximum = 99;
        numHours.Minimum = 0;
        numHours.Font = new Font("Microsoft YaHei UI", 10F);

        // 分
        lblMinutes = new Label();
        lblMinutes.Text = "分:";
        lblMinutes.Location = new Point(110, 15);
        lblMinutes.AutoSize = true;
        
        numMinutes = new NumericUpDown();
        numMinutes.Location = new Point(135, 12);
        numMinutes.Size = new Size(60, 25);
        numMinutes.Maximum = 59;
        numMinutes.Minimum = 0;
        numMinutes.Font = new Font("Microsoft YaHei UI", 10F);

        // 秒
        lblSeconds = new Label();
        lblSeconds.Text = "秒:";
        lblSeconds.Location = new Point(210, 15);
        lblSeconds.AutoSize = true;
        
        numSeconds = new NumericUpDown();
        numSeconds.Location = new Point(235, 12);
        numSeconds.Size = new Size(60, 25);
        numSeconds.Maximum = 59;
        numSeconds.Minimum = 0;
        numSeconds.Font = new Font("Microsoft YaHei UI", 10F);

        panelInput.Controls.AddRange(new Control[] { 
            lblHours, numHours, 
            lblMinutes, numMinutes, 
            lblSeconds, numSeconds 
        });

        // 显示面板
        panelDisplay = new Panel();
        panelDisplay.Location = new Point(20, 80);
        panelDisplay.Size = new Size(310, 80);
        panelDisplay.BackColor = Color.White;
        panelDisplay.BorderStyle = BorderStyle.FixedSingle;

        lblTime = new Label();
        lblTime.Text = "00:00:00";
        lblTime.Font = new Font("Consolas", 36F, FontStyle.Bold);
        lblTime.ForeColor = Color.FromArgb(50, 50, 80);
        lblTime.TextAlign = ContentAlignment.MiddleCenter;
        lblTime.Dock = DockStyle.Fill;
        
        panelDisplay.Controls.Add(lblTime);

        // 按钮面板
        panelButtons = new Panel();
        panelButtons.Location = new Point(20, 175);
        panelButtons.Size = new Size(310, 45);

        btnStart = new Button();
        btnStart.Text = "▶ 开始";
        btnStart.Location = new Point(5, 5);
        btnStart.Size = new Size(90, 35);
        btnStart.BackColor = Color.FromArgb(76, 175, 80);
        btnStart.ForeColor = Color.White;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.Cursor = Cursors.Hand;
        btnStart.Click += BtnStart_Click;

        btnPause = new Button();
        btnPause.Text = "⏸ 暂停";
        btnPause.Location = new Point(105, 5);
        btnPause.Size = new Size(90, 35);
        btnPause.BackColor = Color.FromArgb(255, 152, 0);
        btnPause.ForeColor = Color.White;
        btnPause.FlatStyle = FlatStyle.Flat;
        btnPause.FlatAppearance.BorderSize = 0;
        btnPause.Cursor = Cursors.Hand;
        btnPause.Enabled = false;
        btnPause.Click += BtnPause_Click;

        btnReset = new Button();
        btnReset.Text = "↺ 重置";
        btnReset.Location = new Point(205, 5);
        btnReset.Size = new Size(90, 35);
        btnReset.BackColor = Color.FromArgb(158, 158, 158);
        btnReset.ForeColor = Color.White;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.Cursor = Cursors.Hand;
        btnReset.Click += BtnReset_Click;

        panelButtons.Controls.AddRange(new Control[] { btnStart, btnPause, btnReset });

        // 置顶复选框
        chkTopMost = new CheckBox();
        chkTopMost.Text = "始终置顶";
        chkTopMost.Location = new Point(25, 235);
        chkTopMost.AutoSize = true;
        chkTopMost.CheckedChanged += ChkTopMost_CheckedChanged;

        // 添加所有控件到窗体
        Controls.AddRange(new Control[] { panelInput, panelDisplay, panelButtons, chkTopMost });

        ResumeLayout(false);
        PerformLayout();
    }
}
