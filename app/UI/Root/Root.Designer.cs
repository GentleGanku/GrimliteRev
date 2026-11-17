using System.ComponentModel;
using System.Windows.Forms;

namespace Grimoire.UI
{
    partial class Root
    {
        private IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.nTray = new System.Windows.Forms.NotifyIcon(this.components);
            this.prgLoader = new ThemeProgressBar();
            this.MenuMain = new System.Windows.Forms.MenuStrip();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rtbPing = new System.Windows.Forms.RichTextBox();
            this.cbCells = new ThemeComboBox();
            this.cbPads = new ThemeComboBox2();
            this.btnGetCurrentCell = new ThemeButton();
            this.btnJump = new ThemeButton();
            this.MenuStrip1 = new ThemeMenuStrip();
            this.grimliteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.botToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.managerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadBotToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fastTravelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadersgrabbersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hotkeysToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pluginManagerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cosmeticsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pingMonitorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FPSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBox2 = new System.Windows.Forms.ToolStripTextBox();
            this.loginToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripComboBoxLoginServer = new System.Windows.Forms.ToolStripComboBox();
            this.quickLoginStartupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.packetsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.snifferToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.spammerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tampererToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.infRangeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.provokeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.enemyMagnetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lagKillerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.skipCutscenesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.walkSpeedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bankToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reloadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pluginsStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.camouflageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.privateModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.anonymousModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundOfficialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundFabledForestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundMountainsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deathAdsHiderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.antiAfkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.discordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.supportMeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.GamePanel = new ThemePanel();
            this.panel1.SuspendLayout();
            this.MenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // nTray
            // 
            this.nTray.Icon = global::Properties.Resources.GrimoireIcon;
            this.nTray.Text = "Grimlite Rev";
            this.nTray.Visible = true;
            this.nTray.MouseClick += new System.Windows.Forms.MouseEventHandler(this.nTray_MouseClick);
            // 
            // prgLoader
            // 
            this.prgLoader.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.prgLoader.Location = new System.Drawing.Point(12, 276);
            this.prgLoader.Name = "prgLoader";
            this.prgLoader.Size = new System.Drawing.Size(936, 23);
            this.prgLoader.TabIndex = 21;
            // 
            // MenuMain
            // 
            this.MenuMain.Dock = System.Windows.Forms.DockStyle.None;
            this.MenuMain.Location = new System.Drawing.Point(0, 0);
            this.MenuMain.Name = "MenuMain";
            this.MenuMain.Padding = new System.Windows.Forms.Padding(3, 2, 0, 2);
            this.MenuMain.Size = new System.Drawing.Size(202, 24);
            this.MenuMain.TabIndex = 37;
            this.MenuMain.Text = "pluginHolder";
            this.MenuMain.Visible = false;
            this.MenuMain.ItemAdded += new System.Windows.Forms.ToolStripItemEventHandler(this.pluginAdded);
            this.MenuMain.ItemRemoved += new System.Windows.Forms.ToolStripItemEventHandler(this.pluginRemoved);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.rtbPing);
            this.panel1.Controls.Add(this.cbCells);
            this.panel1.Controls.Add(this.cbPads);
            this.panel1.Controls.Add(this.btnGetCurrentCell);
            this.panel1.Controls.Add(this.btnJump);
            this.panel1.Controls.Add(this.MenuStrip1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panel1.Size = new System.Drawing.Size(960, 24);
            this.panel1.TabIndex = 39;
            // 
            // rtbPing
            // 
            this.rtbPing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbPing.AutoWordSelection = true;
            this.rtbPing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbPing.Location = new System.Drawing.Point(662, 4);
            this.rtbPing.Margin = new System.Windows.Forms.Padding(0);
            this.rtbPing.Multiline = false;
            this.rtbPing.Name = "rtbPing";
            this.rtbPing.ReadOnly = true;
            this.rtbPing.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.rtbPing.Size = new System.Drawing.Size(56, 15);
            this.rtbPing.TabIndex = 37;
            this.rtbPing.Text = "";
            this.rtbPing.Visible = false;
            // 
            // cbCells
            // 
            this.cbCells.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbCells.FormattingEnabled = true;
            this.cbCells.Location = new System.Drawing.Point(719, 1);
            this.cbCells.MaxDropDownItems = 50;
            this.cbCells.Name = "cbCells";
            this.cbCells.onUnique = false;
            this.cbCells.Size = new System.Drawing.Size(82, 21);
            this.cbCells.TabIndex = 18;
            this.cbCells.DropDown += new System.EventHandler(this.cbCells_Click);
            // 
            // cbPads
            // 
            this.cbPads.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbPads.FormattingEnabled = true;
            this.cbPads.ItemHeight = 15;
            this.cbPads.Location = new System.Drawing.Point(802, 1);
            this.cbPads.MaxDropDownItems = 20;
            this.cbPads.Name = "cbPads";
            this.cbPads.onUnique = false;
            this.cbPads.Size = new System.Drawing.Size(75, 21);
            this.cbPads.Sorted = true;
            this.cbPads.TabIndex = 19;
            this.cbPads.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbPads_DrawItem);
            this.cbPads.DropDown += new System.EventHandler(this.cbPads_Click);
            // 
            // btnGetCurrentCell
            // 
            this.btnGetCurrentCell.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGetCurrentCell.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnGetCurrentCell.BackColorUseGeneric = false;
            this.btnGetCurrentCell.Checked = false;
            this.btnGetCurrentCell.Location = new System.Drawing.Point(878, 1);
            this.btnGetCurrentCell.Name = "btnGetCurrentCell";
            this.btnGetCurrentCell.Size = new System.Drawing.Size(18, 21);
            this.btnGetCurrentCell.TabIndex = 36;
            this.btnGetCurrentCell.Text = "<";
            this.btnGetCurrentCell.Click += new System.EventHandler(this.btnGetCurrentCell_Click);
            // 
            // btnJump
            // 
            this.btnJump.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnJump.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnJump.BackColorUseGeneric = false;
            this.btnJump.Checked = false;
            this.btnJump.Location = new System.Drawing.Point(895, 1);
            this.btnJump.Name = "btnJump";
            this.btnJump.Size = new System.Drawing.Size(62, 21);
            this.btnJump.TabIndex = 28;
            this.btnJump.Text = "Jump";
            this.btnJump.Click += new System.EventHandler(this.btnJump_Click);
            // 
            // MenuStrip1
            // 
            this.MenuStrip1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.MenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.grimliteToolStripMenuItem,
            this.botToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.packetsToolStripMenuItem,
            this.bankToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.pluginsStrip,
            this.moreToolStripMenuItem});
            this.MenuStrip1.Location = new System.Drawing.Point(0, 0);
            this.MenuStrip1.Name = "MenuStrip1";
            this.MenuStrip1.Padding = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.MenuStrip1.Size = new System.Drawing.Size(960, 24);
            this.MenuStrip1.TabIndex = 20;
            this.MenuStrip1.Text = "darkMenuStrip1";
            this.MenuStrip1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MenuMain_MouseDown);
            // 
            // grimliteToolStripMenuItem
            // 
            this.grimliteToolStripMenuItem.Font = Theme.Fonts.Menu;
            this.grimliteToolStripMenuItem.Name = "grimliteToolStripMenuItem";
            this.grimliteToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.grimliteToolStripMenuItem.Text = "About";
            this.grimliteToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.grimliteToolStripMenuItem.Click += new System.EventHandler(this.grimliteToolStripMenuItem_Click);
            // 
            // botToolStripMenuItem
            // 
            this.botToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.botToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadBotToolStripMenuItem,
            this.startToolStripMenuItem,
            this.stopToolStripMenuItem,
            this.managerToolStripMenuItem,
            this.logsToolStripMenuItem1});
            this.botToolStripMenuItem.Name = "botToolStripMenuItem";
            this.botToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.botToolStripMenuItem.Text = "Bot";
            this.botToolStripMenuItem.DropDownOpening += new System.EventHandler(this.botToolStripMenuItem_DropDownOpening);
            // 
            // startToolStripMenuItem
            // 
            this.startToolStripMenuItem.Enabled = false;
            this.startToolStripMenuItem.Name = "startToolStripMenuItem";
            this.startToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.startToolStripMenuItem.Text = "Start";
            this.startToolStripMenuItem.Click += new System.EventHandler(this.startToolStripMenuItem_Click);
            // 
            // stopToolStripMenuItem
            // 
            this.stopToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.stopToolStripMenuItem.Enabled = false;
            this.stopToolStripMenuItem.Name = "stopToolStripMenuItem";
            this.stopToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.stopToolStripMenuItem.Text = "Stop";
            this.stopToolStripMenuItem.Click += new System.EventHandler(this.stopToolStripMenuItem_Click);
            // 
            // managerToolStripMenuItem
            // 
            this.managerToolStripMenuItem.Name = "managerToolStripMenuItem";
            this.managerToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.managerToolStripMenuItem.Text = "Manager";
            this.managerToolStripMenuItem.Click += new System.EventHandler(this.managerToolStripMenuItem_Click);
            // 
            // loadBotToolStripMenuItem
            // 
            this.loadBotToolStripMenuItem.Name = "loadBotToolStripMenuItem";
            this.loadBotToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.loadBotToolStripMenuItem.Text = "Load";
            this.loadBotToolStripMenuItem.Click += new System.EventHandler(this.loadBotToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fastTravelsToolStripMenuItem,
            this.loadersgrabbersToolStripMenuItem,
            this.hotkeysToolStripMenuItem,
            this.pluginManagerToolStripMenuItem,
            this.cosmeticsToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // fastTravelsToolStripMenuItem
            // 
            this.fastTravelsToolStripMenuItem.Name = "fastTravelsToolStripMenuItem";
            this.fastTravelsToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.fastTravelsToolStripMenuItem.Text = "Fast Travels";
            this.fastTravelsToolStripMenuItem.Click += new System.EventHandler(this.fastTravelsToolStripMenuItem_Click);
            // 
            // loadersgrabbersToolStripMenuItem
            // 
            this.loadersgrabbersToolStripMenuItem.Name = "loadersgrabbersToolStripMenuItem";
            this.loadersgrabbersToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.loadersgrabbersToolStripMenuItem.Text = "Loaders/Grabbers";
            this.loadersgrabbersToolStripMenuItem.Click += new System.EventHandler(this.loadersgrabbersToolStripMenuItem_Click);
            // 
            // hotkeysToolStripMenuItem
            // 
            this.hotkeysToolStripMenuItem.Name = "hotkeysToolStripMenuItem";
            this.hotkeysToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.hotkeysToolStripMenuItem.Text = "Keyboard Shortcuts";
            this.hotkeysToolStripMenuItem.Click += new System.EventHandler(this.hotkeysToolStripMenuItem_Click);
            // 
            // pluginManagerToolStripMenuItem
            // 
            this.pluginManagerToolStripMenuItem.Name = "pluginManagerToolStripMenuItem";
            this.pluginManagerToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.pluginManagerToolStripMenuItem.Text = "Plugin Manager";
            this.pluginManagerToolStripMenuItem.Click += new System.EventHandler(this.pluginManagerToolStripMenuItem_Click);
            // 
            // cosmeticsToolStripMenuItem
            // 
            this.cosmeticsToolStripMenuItem.Name = "cosmeticsToolStripMenuItem";
            this.cosmeticsToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.cosmeticsToolStripMenuItem.Text = "Cosmetics Panel";
            this.cosmeticsToolStripMenuItem.Click += new System.EventHandler(this.cosmeticsToolStripMenuItem_Click);
            // 
            // logsToolStripMenuItem1
            // 
            this.logsToolStripMenuItem1.Name = "logsToolStripMenuItem1";
            this.logsToolStripMenuItem1.Size = new System.Drawing.Size(187, 22);
            this.logsToolStripMenuItem1.Text = "Logs";
            this.logsToolStripMenuItem1.Click += new System.EventHandler(this.logsToolStripMenuItem1_Click);
            // 
            // pingMonitorToolStripMenuItem
            // 
            this.pingMonitorToolStripMenuItem.Name = "pingMonitorToolStripMenuItem";
            this.pingMonitorToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.pingMonitorToolStripMenuItem.Text = "Ping Monitor";
            this.pingMonitorToolStripMenuItem.Click += new System.EventHandler(this.pingMonitorToolStripMenuItem_Click);
            // 
            // FPSToolStripMenuItem
            // 
            this.FPSToolStripMenuItem.CheckOnClick = true;
            this.FPSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBox2});
            this.FPSToolStripMenuItem.Name = "FPSToolStripMenuItem";
            this.FPSToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.FPSToolStripMenuItem.Text = "FPS Limiter";
            this.FPSToolStripMenuItem.Click += new System.EventHandler(this.FPSToolStripMenuItem_Click);
            // 
            // toolStripTextBox2
            // 
            this.toolStripTextBox2.Name = "toolStripTextBox2";
            this.toolStripTextBox2.Size = new System.Drawing.Size(100, 23);
            this.toolStripTextBox2.Text = "60";
            this.toolStripTextBox2.TextChanged += new System.EventHandler(this.toolStripTextBox2_TextChanged);
            // 
            // loginToolStripMenuItem
            // 
            this.loginToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripComboBoxLoginServer,
            this.quickLoginStartupToolStripMenuItem});
            this.loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            this.loginToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.loginToolStripMenuItem.Text = "Quick Login";
            this.loginToolStripMenuItem.Click += new System.EventHandler(this.loginToolStripMenuItem_Click);
            // 
            // toolStripComboBoxLoginServer
            // 
            this.toolStripComboBoxLoginServer.Name = "toolStripComboBoxLoginServer";
            this.toolStripComboBoxLoginServer.Size = new System.Drawing.Size(121, 23);
            this.toolStripComboBoxLoginServer.Text = "Server";
            this.toolStripComboBoxLoginServer.SelectedIndexChanged += new System.EventHandler(this.toolStripComboBoxLoginServer_Click);
            //
            // quickLoginStartupToolStripMenuItem
            //
            this.quickLoginStartupToolStripMenuItem.CheckOnClick = true;
            this.quickLoginStartupToolStripMenuItem.Name = "quickLoginStartupToolStripMenuItem";
            this.quickLoginStartupToolStripMenuItem.Size = new System.Drawing.Size(225, 22);
            this.quickLoginStartupToolStripMenuItem.Text = "Automatic upon App Startup";
            this.quickLoginStartupToolStripMenuItem.Click += new System.EventHandler(this.quickLoginStartupToolStripMenuItem_Click);
            // 
            // packetsToolStripMenuItem
            // 
            this.packetsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.snifferToolStripMenuItem,
            this.spammerToolStripMenuItem,
            this.tampererToolStripMenuItem});
            this.packetsToolStripMenuItem.Name = "packetsToolStripMenuItem";
            this.packetsToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.packetsToolStripMenuItem.Text = "Packets";
            // 
            // snifferToolStripMenuItem
            // 
            this.snifferToolStripMenuItem.Name = "snifferToolStripMenuItem";
            this.snifferToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.snifferToolStripMenuItem.Text = "Sniffer";
            this.snifferToolStripMenuItem.Click += new System.EventHandler(this.snifferToolStripMenuItem_Click);
            // 
            // spammerToolStripMenuItem
            // 
            this.spammerToolStripMenuItem.Name = "spammerToolStripMenuItem";
            this.spammerToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.spammerToolStripMenuItem.Text = "Spammer";
            this.spammerToolStripMenuItem.Click += new System.EventHandler(this.spammerToolStripMenuItem_Click);
            // 
            // tampererToolStripMenuItem
            // 
            this.tampererToolStripMenuItem.Name = "tampererToolStripMenuItem";
            this.tampererToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.tampererToolStripMenuItem.Text = "Tamperer";
            this.tampererToolStripMenuItem.Click += new System.EventHandler(this.tampererToolStripMenuItem_Click);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.infRangeToolStripMenuItem,
            this.provokeToolStripMenuItem1,
            this.enemyMagnetToolStripMenuItem,
            this.lagKillerToolStripMenuItem,
            this.skipCutscenesToolStripMenuItem,
            this.walkSpeedToolStripMenuItem,
            this.antiAfkToolStripMenuItem,
            this.deathAdsHiderToolStripMenuItem,
            this.anonymousModeToolStripMenuItem});
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.optionsToolStripMenuItem.Text = "Game Options";
            // 
            // infRangeToolStripMenuItem
            // 
            this.infRangeToolStripMenuItem.CheckOnClick = true;
            this.infRangeToolStripMenuItem.Name = "infRangeToolStripMenuItem";
            this.infRangeToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.infRangeToolStripMenuItem.Text = "Infinite Range";
            this.infRangeToolStripMenuItem.CheckedChanged += new System.EventHandler(this.infRangeToolStripMenuItem_Click);
            // 
            // provokeToolStripMenuItem1
            // 
            this.provokeToolStripMenuItem1.CheckOnClick = true;
            this.provokeToolStripMenuItem1.Name = "provokeToolStripMenuItem1";
            this.provokeToolStripMenuItem1.Size = new System.Drawing.Size(209, 22);
            this.provokeToolStripMenuItem1.Text = "Provoke Monsters in Cell";
            this.provokeToolStripMenuItem1.CheckedChanged += new System.EventHandler(this.provokeToolStripMenuItem1_Click);
            this.provokeToolStripMenuItem1.Click += new System.EventHandler(this.provokeToolStripMenuItem1_Clicked);
            // 
            // enemyMagnetToolStripMenuItem
            // 
            this.enemyMagnetToolStripMenuItem.CheckOnClick = true;
            this.enemyMagnetToolStripMenuItem.Name = "enemyMagnetToolStripMenuItem";
            this.enemyMagnetToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.enemyMagnetToolStripMenuItem.Text = "Target Magnet";
            this.enemyMagnetToolStripMenuItem.CheckedChanged += new System.EventHandler(this.enemyMagnetToolStripMenuItem_Click);
            // 
            // lagKillerToolStripMenuItem
            // 
            this.lagKillerToolStripMenuItem.CheckOnClick = true;
            this.lagKillerToolStripMenuItem.Name = "lagKillerToolStripMenuItem";
            this.lagKillerToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.lagKillerToolStripMenuItem.Text = "Lag Killer";
            this.lagKillerToolStripMenuItem.CheckedChanged += new System.EventHandler(this.lagKillerToolStripMenuItem_Click);
            // 
            // skipCutscenesToolStripMenuItem
            // 
            this.skipCutscenesToolStripMenuItem.CheckOnClick = true;
            this.skipCutscenesToolStripMenuItem.Name = "skipCutscenesToolStripMenuItem";
            this.skipCutscenesToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.skipCutscenesToolStripMenuItem.Text = "Skip Cutscenes";
            this.skipCutscenesToolStripMenuItem.CheckedChanged += new System.EventHandler(this.skipCutscenesToolStripMenuItem_Click);
            // 
            // walkSpeedToolStripMenuItem
            // 
            this.walkSpeedToolStripMenuItem.CheckOnClick = true;
            this.walkSpeedToolStripMenuItem.Name = "walkSpeedToolStripMenuItem";
            this.walkSpeedToolStripMenuItem.Size = new System.Drawing.Size(209, 22);
            this.walkSpeedToolStripMenuItem.Text = "Fast Walk Speed";
            this.walkSpeedToolStripMenuItem.CheckedChanged += new System.EventHandler(this.walkSpeedToolStripMenuItem_Click);
            // 
            // bankToolStripMenuItem
            // 
            this.bankToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reloadToolStripMenuItem});
            this.bankToolStripMenuItem.Name = "bankToolStripMenuItem";
            this.bankToolStripMenuItem.Size = new System.Drawing.Size(45, 20);
            this.bankToolStripMenuItem.Text = "Bank";
            this.bankToolStripMenuItem.Click += new System.EventHandler(this.bankToolStripMenuItem_Click);
            // 
            // reloadToolStripMenuItem
            // 
            this.reloadToolStripMenuItem.Name = "reloadToolStripMenuItem";
            this.reloadToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.reloadToolStripMenuItem.Text = "Reload";
            this.reloadToolStripMenuItem.Click += new System.EventHandler(this.reloadToolStripMenuItem_Click);
            // 
            // pluginsStrip
            // 
            this.pluginsStrip.Name = "pluginsStrip";
            this.pluginsStrip.Size = new System.Drawing.Size(58, 20);
            this.pluginsStrip.Text = "Plugins";
            this.pluginsStrip.Click += new System.EventHandler(this.pluginsStrip_Click);
            //
            // settingsToolStripMenuItem
            //
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.backgroundToolStripMenuItem,
            this.camouflageToolStripMenuItem,
            this.privateModeToolStripMenuItem,
            this.pingMonitorToolStripMenuItem,
            this.loginToolStripMenuItem,
            this.FPSToolStripMenuItem,
            this.optionsToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // antiAfkToolStripMenuItem
            // 
            this.antiAfkToolStripMenuItem.CheckOnClick = true;
            this.antiAfkToolStripMenuItem.Name = "antiAfkToolStripMenuItem";
            this.antiAfkToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.antiAfkToolStripMenuItem.Text = "Anti-AFK";
            this.antiAfkToolStripMenuItem.Click += new System.EventHandler(this.antiAfkToolStripMenuItem_Click);
            // 
            // deathAdsHiderToolStripMenuItem
            // 
            this.deathAdsHiderToolStripMenuItem.CheckOnClick = true;
            this.deathAdsHiderToolStripMenuItem.Name = "deathAdsHiderToolStripMenuItem";
            this.deathAdsHiderToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deathAdsHiderToolStripMenuItem.Text = "Hide Death Ads";
            this.deathAdsHiderToolStripMenuItem.Click += new System.EventHandler(this.deathAdsHiderToolStripMenuItem_Click);
            // 
            // backgroundToolStripMenuItem
            // 
            this.backgroundToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.backgroundOfficialToolStripMenuItem,
            this.backgroundFabledForestToolStripMenuItem,
            this.backgroundMountainsToolStripMenuItem});
            this.backgroundToolStripMenuItem.Name = "backgroundToolStripMenuItem";
            this.backgroundToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.backgroundToolStripMenuItem.Text = "Game Background";
            // 
            // backgroundOfficialToolStripMenuItem
            // 
            this.backgroundOfficialToolStripMenuItem.Name = "backgroundOfficialToolStripMenuItem";
            this.backgroundOfficialToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.backgroundOfficialToolStripMenuItem.Text = "Official Default";
            this.backgroundOfficialToolStripMenuItem.Click += new System.EventHandler(this.backgroundToolStripMenuItem_Click);
            // 
            // backgroundFabledForestToolStripMenuItem
            // 
            this.backgroundFabledForestToolStripMenuItem.Name = "backgroundFabledForestToolStripMenuItem";
            this.backgroundFabledForestToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.backgroundFabledForestToolStripMenuItem.Text = "Fabled Forest";
            this.backgroundFabledForestToolStripMenuItem.Click += new System.EventHandler(this.backgroundToolStripMenuItem_Click);
            // 
            // backgroundMountainsToolStripMenuItem
            // 
            this.backgroundMountainsToolStripMenuItem.Name = "backgroundMountainsToolStripMenuItem";
            this.backgroundMountainsToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.backgroundMountainsToolStripMenuItem.Text = "Mountains in the North";
            this.backgroundMountainsToolStripMenuItem.Click += new System.EventHandler(this.backgroundToolStripMenuItem_Click);
            // 
            // anonymousModeToolStripMenuItem
            // 
            this.anonymousModeToolStripMenuItem.CheckOnClick = true;
            this.anonymousModeToolStripMenuItem.Name = "anonymousModeToolStripMenuItem";
            this.anonymousModeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.anonymousModeToolStripMenuItem.Text = "Anonymous Mode";
            this.anonymousModeToolStripMenuItem.Click += new System.EventHandler(this.anonymousModeToolStripMenuItem_Click);
            // 
            // privateModeToolStripMenuItem
            // 
            this.privateModeToolStripMenuItem.CheckOnClick = true;
            this.privateModeToolStripMenuItem.Name = "privateModeToolStripMenuItem";
            this.privateModeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.privateModeToolStripMenuItem.Text = "Private Mode";
            this.privateModeToolStripMenuItem.Click += new System.EventHandler(this.privateModeToolStripMenuItem_Click);
            //
            // camouflageToolStripMenuItem
            //
            this.camouflageToolStripMenuItem.CheckOnClick = true;
            this.camouflageToolStripMenuItem.Name = "camouflageToolStripMenuItem";
            this.camouflageToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.camouflageToolStripMenuItem.Text = "Camouflage";
            this.camouflageToolStripMenuItem.Click += new System.EventHandler(this.camouflageToolStripMenuItem_Click);
            // 
            // moreToolStripMenuItem
            // 
            this.moreToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.discordToolStripMenuItem,
            this.supportMeToolStripMenuItem});
            this.moreToolStripMenuItem.Name = "moreToolStripMenuItem";
            this.moreToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.moreToolStripMenuItem.Text = "More";
            //
            // discordToolStripMenuItem
            //
            this.discordToolStripMenuItem.Name = "discordToolStripMenuItem";
            this.discordToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.discordToolStripMenuItem.Text = "Discord Community";
            this.discordToolStripMenuItem.Click += new System.EventHandler(this.discordToolStripMenuItem_Click);
            //
            // supportMeToolStripMenuItem
            //
            this.supportMeToolStripMenuItem.Name = "supportMeToolStripMenuItem";
            this.supportMeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.supportMeToolStripMenuItem.Text = "Support with Ko-fi";
            this.supportMeToolStripMenuItem.Click += new System.EventHandler(this.supportMeToolStripMenuItem_Click);
            // 
            // GamePanel
            // 
            this.GamePanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GamePanel.Location = new System.Drawing.Point(0, 24);
            this.GamePanel.Name = "GamePanel";
            this.GamePanel.Size = new System.Drawing.Size(960, 551);
            this.GamePanel.TabIndex = 40;
            // 
            // Root
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 575);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.prgLoader);
            this.Controls.Add(this.GamePanel);
            this.Controls.Add(this.MenuMain);
            this.KeyPreview = true;
            this.Name = "Root";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grimlite Rev";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Root_FormClosing);
            this.Load += new System.EventHandler(this.Root_Load);
            this.Shown += new System.EventHandler(this.Root_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.customTravel_KeyPress);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.MenuStrip1.ResumeLayout(false);
            this.MenuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public MenuStrip MenuMain;
        public RichTextBox rtbPing;
        public ThemeMenuStrip MenuStrip1;
        public ToolStripMenuItem stopToolStripMenuItem;
        public ToolStripMenuItem pingMonitorToolStripMenuItem;
        public ToolStripMenuItem loginToolStripMenuItem;
        public ToolStripComboBox toolStripComboBoxLoginServer;
        private ToolStripMenuItem quickLoginStartupToolStripMenuItem;
        public ToolStripMenuItem optionsToolStripMenuItem;
        public ToolStripMenuItem infRangeToolStripMenuItem;
        public ToolStripMenuItem provokeToolStripMenuItem1;
        public ToolStripMenuItem enemyMagnetToolStripMenuItem;
        public ToolStripMenuItem lagKillerToolStripMenuItem;
        public ToolStripMenuItem skipCutscenesToolStripMenuItem;
        public ToolStripMenuItem bankToolStripMenuItem;
        public ToolStripMenuItem reloadToolStripMenuItem;
        public ToolStripMenuItem pluginsStrip;
        public ToolStripMenuItem settingsToolStripMenuItem;
        public ToolStripMenuItem camouflageToolStripMenuItem;
        public ToolStripMenuItem privateModeToolStripMenuItem;
        public ToolStripMenuItem anonymousModeToolStripMenuItem;
        public ToolStripMenuItem backgroundToolStripMenuItem;
        public ToolStripMenuItem backgroundOfficialToolStripMenuItem;
        public ToolStripMenuItem backgroundFabledForestToolStripMenuItem;
        public ToolStripMenuItem backgroundMountainsToolStripMenuItem;
        public ToolStripMenuItem deathAdsHiderToolStripMenuItem;
        public ToolStripMenuItem antiAfkToolStripMenuItem;
        private NotifyIcon nTray;
        private ThemeProgressBar prgLoader;
        private Panel panel1;
        private ThemeComboBox cbCells;
        private ThemeComboBox2 cbPads;
        private ThemeButton btnGetCurrentCell;
        private ThemeButton btnJump;
        private ToolStripMenuItem grimliteToolStripMenuItem;
        private ToolStripMenuItem botToolStripMenuItem;
        private ToolStripMenuItem startToolStripMenuItem;
        private ToolStripMenuItem managerToolStripMenuItem;
        private ToolStripMenuItem loadBotToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem fastTravelsToolStripMenuItem;
        private ToolStripMenuItem loadersgrabbersToolStripMenuItem;
        private ToolStripMenuItem hotkeysToolStripMenuItem;
        private ToolStripMenuItem pluginManagerToolStripMenuItem;
        private ToolStripMenuItem cosmeticsToolStripMenuItem;
        private ToolStripMenuItem logsToolStripMenuItem1;
        private ToolStripMenuItem FPSToolStripMenuItem;
        private ToolStripTextBox toolStripTextBox2;
        private ToolStripMenuItem packetsToolStripMenuItem;
        private ToolStripMenuItem snifferToolStripMenuItem;
        private ToolStripMenuItem spammerToolStripMenuItem;
        private ToolStripMenuItem tampererToolStripMenuItem;
        public ToolStripMenuItem moreToolStripMenuItem;
        private ToolStripMenuItem discordToolStripMenuItem;
        private ToolStripMenuItem supportMeToolStripMenuItem;
        private ToolStripMenuItem walkSpeedToolStripMenuItem;
        private ThemePanel GamePanel;
    }
}
