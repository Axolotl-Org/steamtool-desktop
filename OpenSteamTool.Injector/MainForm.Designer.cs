namespace OpenSteamTool.Injector;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tabControl = new TabControl();
        tabOverview = new TabPage();
        tabInject = new TabPage();
        tabLua = new TabPage();
        tabSearch = new TabPage();
        lblSearchKeyword = new Label();
        txtSearchKeyword = new TextBox();
        btnSearch = new Button();
        grpSearchResults = new GroupBox();
        listSearchResults = new ListView();
        colResultName = new ColumnHeader();
        colResultAppId = new ColumnHeader();
        btnDownloadSelected = new Button();
        chkAllowOverwrite = new CheckBox();
        tabInfo = new TabPage();
        txtInfo = new WebBrowser();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();

        // === 概览页 ===
        lblLang = new Label();
        cmbLang = new ComboBox();
        lblSteamStatus = new Label();
        lblSteamStatusValue = new Label();
        lblSteamPath = new Label();
        txtSteamPath = new TextBox();
        btnBrowseSteam = new Button();
        btnApplySteamPath = new Button();
        grpDllStatus = new GroupBox();
        lblOpenSteamToolStatus = new Label();
        lblDwmapiStatus = new Label();
        lblWinmmStatus = new Label();
        btnRefreshStatus = new Button();

        // === 注入页 ===
        pnlTop = new Panel();
        lblZipPath = new Label();
        txtZipPath = new TextBox();
        btnBrowseZip = new Button();
        lblZipHint = new Label();
        btnDeploy = new Button();
        chkForceOverwrite = new CheckBox();
        grpResult = new GroupBox();
        txtDeployLog = new TextBox();
        grpControlSteam = new GroupBox();
        btnStopSteam = new Button();
        btnStartSteam = new Button();
        lblSteamRunning = new Label();
        lblSteamRunningValue = new Label();
        btnTestInject = new Button();
        btnHelp = new Button();

        // === Lua 页 ===
        lblLuaDir = new Label();
        txtLuaDir = new TextBox();
        btnBrowseLuaDir = new Button();
        btnApplyLuaDir = new Button();
        btnRefreshLua = new Button();
        btnOpenLuaDir = new Button();
        grpScripts = new GroupBox();
        listScripts = new ListView();
        colFileName = new ColumnHeader();
        colSize = new ColumnHeader();
        colModified = new ColumnHeader();
        btnImportLua = new Button();
        btnDeleteLua = new Button();
        btnEditLua = new Button();
        grpQuickAdd = new GroupBox();
        lblQuickAddAppId = new Label();
        txtQuickAddAppId = new TextBox();
        lblQuickAddDepotKey = new Label();
        txtQuickAddDepotKey = new TextBox();
        lblQuickAddToken = new Label();
        txtQuickAddToken = new TextBox();
        btnQuickAddCreate = new Button();
        grpScriptContent = new GroupBox();
        txtScriptContent = new TextBox();

        tabControl.SuspendLayout();
        tabOverview.SuspendLayout();
        tabInject.SuspendLayout();
        pnlTop.SuspendLayout();
        tabLua.SuspendLayout();
        tabSearch.SuspendLayout();
        tabInfo.SuspendLayout();
        grpDllStatus.SuspendLayout();
        grpResult.SuspendLayout();
        grpControlSteam.SuspendLayout();
        grpScripts.SuspendLayout();
        grpQuickAdd.SuspendLayout();
        grpScriptContent.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // tabControl
        tabControl.Controls.Add(tabOverview);
        tabControl.Controls.Add(tabInject);
        tabControl.Controls.Add(tabLua);
        tabControl.Controls.Add(tabSearch);
        tabControl.Controls.Add(tabInfo);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(720, 520);
        tabControl.TabIndex = 0;

        // tabOverview
        tabOverview.Controls.Add(cmbLang);
        tabOverview.Controls.Add(lblLang);
        tabOverview.Controls.Add(grpDllStatus);
        tabOverview.Controls.Add(btnRefreshStatus);
        tabOverview.Controls.Add(btnApplySteamPath);
        tabOverview.Controls.Add(btnBrowseSteam);
        tabOverview.Controls.Add(txtSteamPath);
        tabOverview.Controls.Add(lblSteamPath);
        tabOverview.Controls.Add(lblSteamStatusValue);
        tabOverview.Controls.Add(lblSteamStatus);
        tabOverview.Padding = new Padding(10);
        tabOverview.Location = new Point(4, 26);
        tabOverview.Name = "tabOverview";
        tabOverview.Size = new Size(712, 490);
        tabOverview.TabIndex = 0;
        tabOverview.UseVisualStyleBackColor = true;

        // tabInject —— Dock 驱动自动布局，无硬宽
        // Controls.Add 顺序（Dock Z-order 规则：后加的先抢边）：
        //   grpResult(Dock=Fill) 先加 → Z-order最低 → 占中间剩余
        //   pnlTop(Dock=Top) 中间加 → 抢顶
        //   grpControlSteam(Dock=Bottom) 后加 → Z-order最高 → 抢底
        tabInject.Controls.Add(grpResult);
        tabInject.Controls.Add(pnlTop);
        tabInject.Controls.Add(grpControlSteam);
        tabInject.AllowDrop = true;
        tabInject.Padding = new Padding(10);
        tabInject.Location = new Point(4, 26);
        tabInject.Name = "tabInject";
        tabInject.Size = new Size(712, 490);
        tabInject.TabIndex = 1;
        tabInject.UseVisualStyleBackColor = true;
        tabInject.DragEnter += InjectTab_DragEnter;
        tabInject.DragDrop += InjectTab_DragDrop;

        // pnlTop —— 顶部区域（Dock=Top，宽度自动撑满 tab 可用空间）
        // 内部控件保留相对 Location，Anchor 驱动横向伸缩
        pnlTop.SuspendLayout();
        pnlTop.Controls.Add(lblZipPath);
        pnlTop.Controls.Add(txtZipPath);
        pnlTop.Controls.Add(btnBrowseZip);
        pnlTop.Controls.Add(lblZipHint);
        pnlTop.Controls.Add(chkForceOverwrite);
        pnlTop.Controls.Add(btnDeploy);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(10, 10);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(692, 140); // Width 写什么都无所谓，Dock=Top 会覆盖
        pnlTop.TabIndex = 0;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();

        // tabLua
        tabLua.Controls.Add(grpScriptContent);
        tabLua.Controls.Add(grpQuickAdd);
        tabLua.Controls.Add(grpScripts);
        tabLua.Controls.Add(btnApplyLuaDir);
        tabLua.Controls.Add(btnBrowseLuaDir);
        tabLua.Controls.Add(txtLuaDir);
        tabLua.Controls.Add(lblLuaDir);
        tabLua.AllowDrop = true;
        tabLua.Padding = new Padding(10);
        tabLua.Location = new Point(4, 26);
        tabLua.Name = "tabLua";
        tabLua.Size = new Size(712, 490);
        tabLua.TabIndex = 2;
        tabLua.UseVisualStyleBackColor = true;
        tabLua.DragEnter += LuaTab_DragEnter;
        tabLua.DragDrop += LuaTab_DragDrop;

        // tabSearch
        tabSearch.Controls.Add(chkAllowOverwrite);
        tabSearch.Controls.Add(btnDownloadSelected);
        tabSearch.Controls.Add(grpSearchResults);
        tabSearch.Controls.Add(btnSearch);
        tabSearch.Controls.Add(txtSearchKeyword);
        tabSearch.Controls.Add(lblSearchKeyword);
        tabSearch.Padding = new Padding(10);
        tabSearch.Location = new Point(4, 26);
        tabSearch.Name = "tabSearch";
        tabSearch.Size = new Size(712, 490);
        tabSearch.TabIndex = 3;
        tabSearch.UseVisualStyleBackColor = true;

        // lblSearchKeyword
        lblSearchKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSearchKeyword.AutoSize = true;
        lblSearchKeyword.Location = new Point(15, 20);
        lblSearchKeyword.Name = "lblSearchKeyword";
        lblSearchKeyword.Size = new Size(80, 19);
        lblSearchKeyword.TabIndex = 0;

        // txtSearchKeyword
        txtSearchKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearchKeyword.Location = new Point(100, 17);
        txtSearchKeyword.Name = "txtSearchKeyword";
        txtSearchKeyword.Size = new Size(440, 25);
        txtSearchKeyword.TabIndex = 1;

        // btnSearch
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSearch.Location = new Point(546, 16);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(154, 27);
        btnSearch.TabIndex = 2;
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;

        // grpSearchResults —— Anchor=4方向，Width 运行时被覆盖
        grpSearchResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpSearchResults.Controls.Add(listSearchResults);
        grpSearchResults.Controls.Add(btnDownloadSelected);
        grpSearchResults.Controls.Add(chkAllowOverwrite);
        grpSearchResults.Location = new Point(15, 55);
        grpSearchResults.Name = "grpSearchResults";
        grpSearchResults.Size = new Size(670, 370); // 写安全值，Anchor 覆盖
        grpSearchResults.TabIndex = 3;
        grpSearchResults.TabStop = false;

        // listSearchResults
        listSearchResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        listSearchResults.Columns.AddRange(new[] { colResultName, colResultAppId });
        listSearchResults.FullRowSelect = true;
        listSearchResults.GridLines = true;
        listSearchResults.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        listSearchResults.HideSelection = false;
        listSearchResults.Location = new Point(10, 22);
        listSearchResults.MultiSelect = false;
        listSearchResults.Name = "listSearchResults";
        listSearchResults.ShowItemToolTips = true;
        listSearchResults.Size = new Size(665, 290);
        listSearchResults.TabIndex = 0;
        listSearchResults.UseCompatibleStateImageBehavior = false;
        listSearchResults.View = View.Details;

        // colResultName
        colResultName.Text = ""; // 运行时由 ApplyLocalization 设置
        colResultName.Width = 400;

        // colResultAppId
        colResultAppId.Text = "";
        colResultAppId.Width = 100;

        // chkAllowOverwrite
        chkAllowOverwrite.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        chkAllowOverwrite.AutoSize = true;
        chkAllowOverwrite.Checked = true;
        chkAllowOverwrite.CheckState = CheckState.Checked;
        chkAllowOverwrite.Location = new Point(10, 324);
        chkAllowOverwrite.Name = "chkAllowOverwrite";
        chkAllowOverwrite.Size = new Size(260, 23);
        chkAllowOverwrite.TabIndex = 1;
        chkAllowOverwrite.UseVisualStyleBackColor = true;

        // btnDownloadSelected
        btnDownloadSelected.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDownloadSelected.Location = new Point(475, 320);
        btnDownloadSelected.Name = "btnDownloadSelected";
        btnDownloadSelected.Size = new Size(200, 40);
        btnDownloadSelected.TabIndex = 2;
        btnDownloadSelected.UseVisualStyleBackColor = true;
        btnDownloadSelected.Click += BtnDownloadSelected_Click;

        // tabInfo
        tabInfo.Controls.Add(txtInfo);
        tabInfo.Padding = new Padding(10);
        tabInfo.Location = new Point(4, 26);
        tabInfo.Name = "tabInfo";
        tabInfo.Size = new Size(712, 490);
        tabInfo.TabIndex = 4;
        tabInfo.UseVisualStyleBackColor = true;

        // txtInfo
        txtInfo.Dock = DockStyle.Fill;
        txtInfo.Location = new Point(10, 10);
        txtInfo.MinimumSize = new Size(20, 20);
        txtInfo.Name = "txtInfo";
        txtInfo.Size = new Size(692, 470);
        txtInfo.TabIndex = 0;

        // statusStrip
        statusStrip.Dock = DockStyle.Bottom;
        statusStrip.Items.Add(statusLabel);
        statusStrip.Location = new Point(0, 520);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(720, 22);
        statusStrip.TabIndex = 1;

        // statusLabel
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(32, 17);

        // === 概览页控件布局 ===

        // lblLang
        lblLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLang.AutoSize = true;
        lblLang.Location = new Point(520, 20);
        lblLang.Name = "lblLang";
        lblLang.Size = new Size(40, 19);
        lblLang.TabIndex = 10;

        // cmbLang
        cmbLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLang.FormattingEnabled = true;
        cmbLang.Items.AddRange(new object[] { "中文", "English" });
        cmbLang.Location = new Point(590, 17);
        cmbLang.Name = "cmbLang";
        cmbLang.Size = new Size(85, 27);
        cmbLang.TabIndex = 11;
        cmbLang.SelectedIndexChanged += CmbLang_SelectedIndexChanged;

        // lblSteamStatus
        lblSteamStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamStatus.AutoSize = true;
        lblSteamStatus.Location = new Point(15, 20);
        lblSteamStatus.Name = "lblSteamStatus";
        lblSteamStatus.Size = new Size(68, 19);
        lblSteamStatus.TabIndex = 0;

        // lblSteamStatusValue
        lblSteamStatusValue.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamStatusValue.AutoSize = true;
        lblSteamStatusValue.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        lblSteamStatusValue.Location = new Point(85, 20);
        lblSteamStatusValue.Name = "lblSteamStatusValue";
        lblSteamStatusValue.Size = new Size(48, 19);
        lblSteamStatusValue.TabIndex = 1;

        // lblSteamPath
        lblSteamPath.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamPath.AutoSize = true;
        lblSteamPath.Location = new Point(15, 55);
        lblSteamPath.Name = "lblSteamPath";
        lblSteamPath.Size = new Size(68, 19);
        lblSteamPath.TabIndex = 2;

        // txtSteamPath
        txtSteamPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSteamPath.Location = new Point(85, 52);
        txtSteamPath.Name = "txtSteamPath";
        txtSteamPath.ReadOnly = true;
        txtSteamPath.Size = new Size(460, 25);
        txtSteamPath.TabIndex = 3;

        // btnBrowseSteam
        btnBrowseSteam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseSteam.Location = new Point(555, 51);
        btnBrowseSteam.Name = "btnBrowseSteam";
        btnBrowseSteam.Size = new Size(60, 27);
        btnBrowseSteam.TabIndex = 4;
        btnBrowseSteam.UseVisualStyleBackColor = true;
        btnBrowseSteam.Click += BtnBrowseSteam_Click;

        // btnApplySteamPath
        btnApplySteamPath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApplySteamPath.Location = new Point(621, 51);
        btnApplySteamPath.Name = "btnApplySteamPath";
        btnApplySteamPath.Size = new Size(60, 27);
        btnApplySteamPath.TabIndex = 5;
        btnApplySteamPath.UseVisualStyleBackColor = true;
        btnApplySteamPath.Click += BtnApplySteamPath_Click;

        // grpDllStatus
        grpDllStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpDllStatus.Controls.Add(lblOpenSteamToolStatus);
        grpDllStatus.Controls.Add(lblDwmapiStatus);
        grpDllStatus.Controls.Add(lblWinmmStatus);
        grpDllStatus.Location = new Point(15, 95);
        grpDllStatus.Name = "grpDllStatus";
        grpDllStatus.Size = new Size(670, 140);
        grpDllStatus.TabIndex = 6;
        grpDllStatus.TabStop = false;

        // lblOpenSteamToolStatus
        lblOpenSteamToolStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblOpenSteamToolStatus.AutoSize = true;
        lblOpenSteamToolStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblOpenSteamToolStatus.Location = new Point(20, 35);
        lblOpenSteamToolStatus.Name = "lblOpenSteamToolStatus";
        lblOpenSteamToolStatus.Size = new Size(300, 19);
        lblOpenSteamToolStatus.TabIndex = 0;

        // lblDwmapiStatus
        lblDwmapiStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDwmapiStatus.AutoSize = true;
        lblDwmapiStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblDwmapiStatus.Location = new Point(20, 65);
        lblDwmapiStatus.Name = "lblDwmapiStatus";
        lblDwmapiStatus.Size = new Size(200, 19);
        lblDwmapiStatus.TabIndex = 1;

        // lblWinmmStatus
        lblWinmmStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblWinmmStatus.AutoSize = true;
        lblWinmmStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblWinmmStatus.Location = new Point(20, 95);
        lblWinmmStatus.Name = "lblWinmmStatus";
        lblWinmmStatus.Size = new Size(180, 19);
        lblWinmmStatus.TabIndex = 2;

        // btnRefreshStatus
        btnRefreshStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRefreshStatus.Location = new Point(15, 245);
        btnRefreshStatus.Name = "btnRefreshStatus";
        btnRefreshStatus.Size = new Size(120, 32);
        btnRefreshStatus.TabIndex = 7;
        btnRefreshStatus.UseVisualStyleBackColor = true;
        btnRefreshStatus.Click += BtnRefreshStatus_Click;

        // === 注入页控件布局 ===
        // 顶层靠 Dock 自动分割，内部子控件靠 Anchor 自动伸缩 —— 零硬宽

        // --- pnlTop 内部（顶栏）---

        // lblZipPath
        lblZipPath.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblZipPath.AutoSize = true;
        lblZipPath.Location = new Point(5, 7);
        lblZipPath.Name = "lblZipPath";
        lblZipPath.Size = new Size(56, 19);
        lblZipPath.TabIndex = 0;

        // txtZipPath —— 横向伸缩靠 Anchor=Left|Right
        txtZipPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtZipPath.AllowDrop = true;
        txtZipPath.Location = new Point(70, 4);
        txtZipPath.Name = "txtZipPath";
        txtZipPath.Size = new Size(485, 25); // Width 写什么都无所谓，Anchor 会覆盖
        txtZipPath.TabIndex = 1;
        txtZipPath.DragEnter += InjectTab_DragEnter;
        txtZipPath.DragDrop += InjectTab_DragDrop;

        // btnBrowseZip
        btnBrowseZip.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseZip.Location = new Point(555, 3);
        btnBrowseZip.Name = "btnBrowseZip";
        btnBrowseZip.Size = new Size(60, 27);
        btnBrowseZip.TabIndex = 2;
        btnBrowseZip.UseVisualStyleBackColor = true;
        btnBrowseZip.Click += BtnBrowseZip_Click;

        // lblZipHint —— 拖放提示
        lblZipHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblZipHint.AutoSize = true;
        lblZipHint.ForeColor = Color.DimGray;
        lblZipHint.Location = new Point(5, 34);
        lblZipHint.Name = "lblZipHint";
        lblZipHint.Size = new Size(260, 19);
        lblZipHint.TabIndex = 8;

        // chkForceOverwrite
        chkForceOverwrite.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        chkForceOverwrite.AutoSize = true;
        chkForceOverwrite.Checked = true;
        chkForceOverwrite.CheckState = CheckState.Checked;
        chkForceOverwrite.Location = new Point(5, 55);
        chkForceOverwrite.Name = "chkForceOverwrite";
        chkForceOverwrite.Size = new Size(160, 23);
        chkForceOverwrite.TabIndex = 3;
        chkForceOverwrite.UseVisualStyleBackColor = true;

        // btnDeploy
        btnDeploy.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDeploy.Location = new Point(5, 78);
        btnDeploy.Name = "btnDeploy";
        btnDeploy.Size = new Size(160, 40);
        btnDeploy.TabIndex = 4;
        btnDeploy.UseVisualStyleBackColor = true;
        btnDeploy.Click += BtnDeploy_Click;

        // --- grpResult（中间日志区）---
        grpResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpResult.Controls.Add(txtDeployLog);
        grpResult.Dock = DockStyle.Fill;
        grpResult.Location = new Point(10, 150);
        grpResult.Name = "grpResult";
        grpResult.Size = new Size(692, 200); // Dock=Fill 会覆盖，写什么都无所谓
        grpResult.TabIndex = 5;
        grpResult.TabStop = false;

        // txtDeployLog —— 在 grpResult 内部 4 方向锚定
        txtDeployLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtDeployLog.BackColor = Color.Black;
        txtDeployLog.ForeColor = Color.LightGreen;
        txtDeployLog.Font = new Font("Consolas", 9F);
        txtDeployLog.Location = new Point(10, 22);
        txtDeployLog.Multiline = true;
        txtDeployLog.Name = "txtDeployLog";
        txtDeployLog.ReadOnly = true;
        txtDeployLog.ScrollBars = ScrollBars.Vertical;
        txtDeployLog.Size = new Size(672, 168); // Anchor 覆盖
        txtDeployLog.TabIndex = 0;

        // --- grpControlSteam（底部 Steam 控制条）---
        grpControlSteam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpControlSteam.Controls.Add(btnHelp);
        grpControlSteam.Controls.Add(btnTestInject);
        grpControlSteam.Controls.Add(lblSteamRunning);
        grpControlSteam.Controls.Add(lblSteamRunningValue);
        grpControlSteam.Controls.Add(btnStopSteam);
        grpControlSteam.Controls.Add(btnStartSteam);
        grpControlSteam.Dock = DockStyle.Bottom;
        grpControlSteam.Location = new Point(10, 420);
        grpControlSteam.Name = "grpControlSteam";
        grpControlSteam.Size = new Size(692, 90); // Dock=Bottom 会覆盖宽度
        grpControlSteam.TabIndex = 6;
        grpControlSteam.TabStop = false;

        // lblSteamRunning
        lblSteamRunning.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamRunning.AutoSize = true;
        lblSteamRunning.Location = new Point(15, 30);
        lblSteamRunning.Name = "lblSteamRunning";
        lblSteamRunning.Size = new Size(80, 19);
        lblSteamRunning.TabIndex = 0;

        // lblSteamRunningValue
        lblSteamRunningValue.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamRunningValue.AutoSize = true;
        lblSteamRunningValue.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        lblSteamRunningValue.Location = new Point(98, 30);
        lblSteamRunningValue.Name = "lblSteamRunningValue";
        lblSteamRunningValue.Size = new Size(48, 19);
        lblSteamRunningValue.TabIndex = 1;

        // btnStartSteam
        btnStartSteam.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnStartSteam.Location = new Point(200, 25);
        btnStartSteam.Name = "btnStartSteam";
        btnStartSteam.Size = new Size(100, 30);
        btnStartSteam.TabIndex = 2;
        btnStartSteam.UseVisualStyleBackColor = true;
        btnStartSteam.Click += BtnStartSteam_Click;

        // btnStopSteam
        btnStopSteam.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnStopSteam.Location = new Point(306, 25);
        btnStopSteam.Name = "btnStopSteam";
        btnStopSteam.Size = new Size(100, 30);
        btnStopSteam.TabIndex = 3;
        btnStopSteam.UseVisualStyleBackColor = true;
        btnStopSteam.Click += BtnStopSteam_Click;

        // btnTestInject
        btnTestInject.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTestInject.Location = new Point(395, 25);
        btnTestInject.Name = "btnTestInject";
        btnTestInject.Size = new Size(245, 30);
        btnTestInject.TabIndex = 4;
        btnTestInject.UseVisualStyleBackColor = true;
        btnTestInject.Click += BtnTestInject_Click;

        // btnHelp —— 移进 grpControlSteam，Anchor=Bottom|Right 自动贴底右
        btnHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnHelp.Location = new Point(540, 48);
        btnHelp.Name = "btnHelp";
        btnHelp.Size = new Size(135, 32);
        btnHelp.TabIndex = 7;
        btnHelp.UseVisualStyleBackColor = true;
        btnHelp.Click += BtnHelp_Click;

        // === Lua 页控件布局 ===

        // lblLuaDir
        lblLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblLuaDir.AutoSize = true;
        lblLuaDir.Location = new Point(15, 20);
        lblLuaDir.Name = "lblLuaDir";
        lblLuaDir.Size = new Size(80, 19);
        lblLuaDir.TabIndex = 0;

        // txtLuaDir
        txtLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtLuaDir.Location = new Point(100, 17);
        txtLuaDir.Name = "txtLuaDir";
        txtLuaDir.Size = new Size(440, 25);
        txtLuaDir.TabIndex = 1;

        // btnBrowseLuaDir
        btnBrowseLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseLuaDir.Location = new Point(546, 16);
        btnBrowseLuaDir.Name = "btnBrowseLuaDir";
        btnBrowseLuaDir.Size = new Size(60, 27);
        btnBrowseLuaDir.TabIndex = 2;
        btnBrowseLuaDir.UseVisualStyleBackColor = true;
        btnBrowseLuaDir.Click += BtnBrowseLuaDir_Click;

        // btnApplyLuaDir
        btnApplyLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApplyLuaDir.Location = new Point(612, 16);
        btnApplyLuaDir.Name = "btnApplyLuaDir";
        btnApplyLuaDir.Size = new Size(88, 27);
        btnApplyLuaDir.TabIndex = 3;
        btnApplyLuaDir.UseVisualStyleBackColor = true;
        btnApplyLuaDir.Click += BtnApplyLuaDir_Click;

        // btnRefreshLua - 移到 grpScripts 右上角
        btnRefreshLua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshLua.Location = new Point(320, 20);
        btnRefreshLua.Name = "btnRefreshLua";
        btnRefreshLua.Size = new Size(55, 24);
        btnRefreshLua.TabIndex = 2;
        btnRefreshLua.UseVisualStyleBackColor = true;
        btnRefreshLua.Click += BtnRefreshLua_Click;

        // btnOpenLuaDir - 移到 grpScripts 右上角
        btnOpenLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOpenLuaDir.Location = new Point(380, 20);
        btnOpenLuaDir.Name = "btnOpenLuaDir";
        btnOpenLuaDir.Size = new Size(55, 24);
        btnOpenLuaDir.TabIndex = 3;
        btnOpenLuaDir.UseVisualStyleBackColor = true;
        btnOpenLuaDir.Click += BtnOpenLuaDir_Click;

        // grpScripts
        grpScripts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpScripts.Controls.Add(btnOpenLuaDir);
        grpScripts.Controls.Add(btnRefreshLua);
        grpScripts.Controls.Add(listScripts);
        grpScripts.Controls.Add(btnImportLua);
        grpScripts.Controls.Add(btnDeleteLua);
        grpScripts.Controls.Add(btnEditLua);
        grpScripts.Location = new Point(15, 50);
        grpScripts.Name = "grpScripts";
        grpScripts.Size = new Size(440, 270);
        grpScripts.TabIndex = 4;
        grpScripts.TabStop = false;

        // listScripts
        listScripts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        listScripts.AllowDrop = true;
        listScripts.Columns.AddRange(new[] { colFileName, colSize, colModified });
        listScripts.FullRowSelect = true;
        listScripts.GridLines = true;
        listScripts.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        listScripts.HideSelection = false;
        listScripts.Location = new Point(10, 52);
        listScripts.MultiSelect = false;
        listScripts.Name = "listScripts";
        listScripts.ShowItemToolTips = true;
        listScripts.Size = new Size(420, 162);
        listScripts.TabIndex = 0;
        listScripts.UseCompatibleStateImageBehavior = false;
        listScripts.View = View.Details;
        listScripts.SelectedIndexChanged += ListScripts_SelectedIndexChanged;
        listScripts.DragEnter += LuaTab_DragEnter;
        listScripts.DragDrop += LuaTab_DragDrop;

        // colFileName
        colFileName.Width = 160;
        // colSize
        colSize.Width = 70;
        // colModified
        colModified.Width = 160;

        // btnImportLua
        btnImportLua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnImportLua.Location = new Point(10, 224);
        btnImportLua.Name = "btnImportLua";
        btnImportLua.Size = new Size(120, 36);
        btnImportLua.TabIndex = 1;
        btnImportLua.UseVisualStyleBackColor = true;
        btnImportLua.Click += BtnImportLua_Click;

        // btnEditLua
        btnEditLua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEditLua.Location = new Point(136, 224);
        btnEditLua.Name = "btnEditLua";
        btnEditLua.Size = new Size(120, 36);
        btnEditLua.TabIndex = 2;
        btnEditLua.UseVisualStyleBackColor = true;
        btnEditLua.Click += BtnEditLua_Click;

        // btnDeleteLua
        btnDeleteLua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDeleteLua.Location = new Point(262, 224);
        btnDeleteLua.Name = "btnDeleteLua";
        btnDeleteLua.Size = new Size(120, 36);
        btnDeleteLua.TabIndex = 3;
        btnDeleteLua.UseVisualStyleBackColor = true;
        btnDeleteLua.Click += BtnDeleteLua_Click;

        // grpQuickAdd —— Anchor=Top|Right，固定贴右
        grpQuickAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        grpQuickAdd.Controls.Add(btnQuickAddCreate);
        grpQuickAdd.Controls.Add(txtQuickAddToken);
        grpQuickAdd.Controls.Add(lblQuickAddToken);
        grpQuickAdd.Controls.Add(txtQuickAddDepotKey);
        grpQuickAdd.Controls.Add(lblQuickAddDepotKey);
        grpQuickAdd.Controls.Add(txtQuickAddAppId);
        grpQuickAdd.Controls.Add(lblQuickAddAppId);
        grpQuickAdd.Location = new Point(465, 50);
        grpQuickAdd.Name = "grpQuickAdd";
        grpQuickAdd.Size = new Size(220, 270); // 右端 685，距 tab 右边 7px 安全
        grpQuickAdd.TabIndex = 5;
        grpQuickAdd.TabStop = false;

        // lblQuickAddAppId
        lblQuickAddAppId.AutoSize = true;
        lblQuickAddAppId.Location = new Point(10, 30);
        lblQuickAddAppId.Name = "lblQuickAddAppId";
        lblQuickAddAppId.Size = new Size(54, 19);
        lblQuickAddAppId.TabIndex = 0;

        // txtQuickAddAppId
        txtQuickAddAppId.Location = new Point(10, 53);
        txtQuickAddAppId.Name = "txtQuickAddAppId";
        txtQuickAddAppId.Size = new Size(215, 25);
        txtQuickAddAppId.TabIndex = 1;

        // lblQuickAddDepotKey
        lblQuickAddDepotKey.AutoSize = true;
        lblQuickAddDepotKey.Location = new Point(10, 83);
        lblQuickAddDepotKey.Name = "lblQuickAddDepotKey";
        lblQuickAddDepotKey.Size = new Size(73, 19);
        lblQuickAddDepotKey.TabIndex = 2;

        // txtQuickAddDepotKey
        txtQuickAddDepotKey.Location = new Point(10, 106);
        txtQuickAddDepotKey.Name = "txtQuickAddDepotKey";
        txtQuickAddDepotKey.Size = new Size(215, 25);
        txtQuickAddDepotKey.TabIndex = 3;

        // lblQuickAddToken
        lblQuickAddToken.AutoSize = true;
        lblQuickAddToken.Location = new Point(10, 136);
        lblQuickAddToken.Name = "lblQuickAddToken";
        lblQuickAddToken.Size = new Size(50, 19);
        lblQuickAddToken.TabIndex = 4;

        // txtQuickAddToken
        txtQuickAddToken.Location = new Point(10, 159);
        txtQuickAddToken.Name = "txtQuickAddToken";
        txtQuickAddToken.Size = new Size(215, 25);
        txtQuickAddToken.TabIndex = 5;

        // btnQuickAddCreate
        btnQuickAddCreate.Location = new Point(10, 200);
        btnQuickAddCreate.Name = "btnQuickAddCreate";
        btnQuickAddCreate.Size = new Size(215, 40);
        btnQuickAddCreate.TabIndex = 6;
        btnQuickAddCreate.UseVisualStyleBackColor = true;
        btnQuickAddCreate.Click += BtnQuickAddCreate_Click;

        // grpScriptContent —— Anchor=4方向，Width 运行时被覆盖
        grpScriptContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpScriptContent.Controls.Add(txtScriptContent);
        grpScriptContent.Location = new Point(15, 330);
        grpScriptContent.Name = "grpScriptContent";
        grpScriptContent.Size = new Size(670, 140); // 写安全值，Anchor 覆盖
        grpScriptContent.TabIndex = 6;
        grpScriptContent.TabStop = false;

        // txtScriptContent
        txtScriptContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtScriptContent.BackColor = Color.White;
        txtScriptContent.Font = new Font("Consolas", 9F);
        txtScriptContent.Location = new Point(10, 22);
        txtScriptContent.Multiline = true;
        txtScriptContent.Name = "txtScriptContent";
        txtScriptContent.ReadOnly = true;
        txtScriptContent.ScrollBars = ScrollBars.Vertical;
        txtScriptContent.Size = new Size(665, 108);
        txtScriptContent.TabIndex = 0;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 542);
        Controls.Add(tabControl);
        Controls.Add(statusStrip);
        Font = new Font("Microsoft YaHei UI", 9F);
        MinimumSize = new Size(720, 540);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Load += MainForm_Load;

        tabControl.ResumeLayout(false);
        tabOverview.ResumeLayout(false);
        tabOverview.PerformLayout();
        tabInject.ResumeLayout(false);
        tabInject.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tabLua.ResumeLayout(false);
        tabLua.PerformLayout();
        tabSearch.ResumeLayout(false);
        tabSearch.PerformLayout();
        tabInfo.ResumeLayout(false);
        grpDllStatus.ResumeLayout(false);
        grpDllStatus.PerformLayout();
        grpResult.ResumeLayout(false);
        grpResult.PerformLayout();
        grpControlSteam.ResumeLayout(false);
        grpControlSteam.PerformLayout();
        grpScripts.ResumeLayout(false);
        grpQuickAdd.ResumeLayout(false);
        grpQuickAdd.PerformLayout();
        grpScriptContent.ResumeLayout(false);
        grpScriptContent.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    // === 控件字段 ===
    private TabControl tabControl;
    private TabPage tabOverview;
    private TabPage tabInject;
    private TabPage tabLua;
    private TabPage tabInfo;
    private WebBrowser txtInfo;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;

    // 概览页
    private Label lblLang;
    private ComboBox cmbLang;
    private Label lblSteamStatus;
    private Label lblSteamStatusValue;
    private Label lblSteamPath;
    private TextBox txtSteamPath;
    private Button btnBrowseSteam;
    private Button btnApplySteamPath;
    private GroupBox grpDllStatus;
    private Label lblOpenSteamToolStatus;
    private Label lblDwmapiStatus;
    private Label lblWinmmStatus;
    private Button btnRefreshStatus;

    // 注入页
    private Panel pnlTop;
    private Label lblZipPath;
    private TextBox txtZipPath;
    private Button btnBrowseZip;
    private Label lblZipHint;
    private Button btnDeploy;
    private CheckBox chkForceOverwrite;
    private GroupBox grpResult;
    private TextBox txtDeployLog;
    private GroupBox grpControlSteam;
    private Label lblSteamRunning;
    private Label lblSteamRunningValue;
    private Button btnStartSteam;
    private Button btnStopSteam;
    private Button btnTestInject;
    private Button btnHelp;

    // Lua 页
    private Label lblLuaDir;
    private TextBox txtLuaDir;
    private Button btnBrowseLuaDir;
    private Button btnApplyLuaDir;
    private Button btnRefreshLua;
    private Button btnOpenLuaDir;
    private GroupBox grpScripts;
    private ListView listScripts;
    private ColumnHeader colFileName;
    private ColumnHeader colSize;
    private ColumnHeader colModified;
    private Button btnImportLua;
    private Button btnDeleteLua;
    private Button btnEditLua;
    private GroupBox grpQuickAdd;
    private Label lblQuickAddAppId;
    private TextBox txtQuickAddAppId;
    private Label lblQuickAddDepotKey;
    private TextBox txtQuickAddDepotKey;
    private Label lblQuickAddToken;
    private TextBox txtQuickAddToken;
    private Button btnQuickAddCreate;
    private GroupBox grpScriptContent;
    private TextBox txtScriptContent;

    // 游戏搜索页
    private TabPage tabSearch;
    private Label lblSearchKeyword;
    private TextBox txtSearchKeyword;
    private Button btnSearch;
    private GroupBox grpSearchResults;
    private ListView listSearchResults;
    private ColumnHeader colResultName;
    private ColumnHeader colResultAppId;
    private Button btnDownloadSelected;
    private CheckBox chkAllowOverwrite;
}
