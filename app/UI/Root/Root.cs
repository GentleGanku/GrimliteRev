using AxShockwaveFlashObjects;
using Grimoire.Botting;
using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Networking;
using Grimoire.Tools;
using Grimoire.Utils;
using System;
using System.Drawing;
using System.Reflection;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Properties;

namespace Grimoire.UI
{
    public partial class Root : ThemedForm
    {
        #region Fields

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        // SetWindowDisplayAffinity values: WDA_MONITOR shows the window as black in screen captures, WDA_NONE as it is.
        private const uint WDA_NONE = 0x0;
        private const uint WDA_MONITOR = 0x1;

        public static List<Form> MainForms = new List<Form>()
        {
            Root.Instance,
            AboutForm.Instance,
            BotManager.Instance,
            CommandColorForm.Instance,
            CosmeticForm.Instance,
            Hotkeys.Instance,
            Loaders.Instance,
            LogForm.Instance,
            PacketLogger.Instance,
            PacketSpammer.Instance,
            PacketTamperer.Instance,
            PluginManager.Instance,
            RawCommandEditor.Instance,
            Travel.Instance,
            UserFriendlyCommandEditor.Instance
        };

        public CancellationTokenSource login_cts;
        private System.Threading.CancellationTokenSource _cts;
        private AxShockwaveFlash Game;

        private string[] presetPads = new string[]
        {
            "Spawn",
            "Center",
            "Left",
            "Right",
            "Top",
            "Bottom",
            "Up",
            "Down"
        };

        // Tracked separately because panel1.Visible reads false until the window is shown, and the constructor applies Camouflage before that.
        private bool menuVisible = true;
        // Set by Ctrl+F12 while Camouflage is on, to show the menu and title until it's pressed again.
        private bool _camouflageRevealed;
        // Whether the bridge last said the Log-in or Server Selection screen is up.
        private bool _loginScreenShown;
        // The last state that wasn't minimized, to tell when the window goes into or out of maximized.
        private FormWindowState _lastWindowState = FormWindowState.Normal;
        // Set while serverCatch selects the saved server, so that selection doesn't log in.
        private bool _selectingServer;

        private Icon defaultIcon;
        private Icon defaultTrayIcon;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates the main window. The ItemBadge.New.Attach list holds the menu items that changed in this version; replace
        /// it on every release. Game Options isn't on it, since DISABLED WHILE CAMOUFLAGED uses the same spot there.
        /// </summary>
        public Root()
        {
            InitializeComponent();
            Theme.SetRole(this, ThemeRole.Text);
            Theme.SetRole(prgLoader, ThemeRole.Background);
            Theme.SetBackRole(prgLoader, ThemeRole.Background);
            PreloadedPlugins = new PluginManager();
            Instance = this;
            pingMonitorToggle();
            defaultIcon = Icon;
            defaultTrayIcon = nTray.Icon;
            camouflageToolStripMenuItem.Checked = AppConfig.GetBool("settings", "camouflage");
            Resize += Root_Resize;
            ApplyCamouflage(camouflageToolStripMenuItem.Checked);
            triggerToggle();
            LoadSettings();
            ItemBadge.New.Attach(botToolStripMenuItem, managerToolStripMenuItem, toolsToolStripMenuItem, loadersgrabbersToolStripMenuItem, settingsToolStripMenuItem, backgroundToolStripMenuItem, camouflageToolStripMenuItem, privateModeToolStripMenuItem, pingMonitorToolStripMenuItem, loginToolStripMenuItem, anonymousModeToolStripMenuItem, moreToolStripMenuItem);
        }

        #endregion

        #region Properties

        public static Root Instance
        {
            get;
            private set;
        }

        public static string PluginsPath
        {
            get;
            private set;
        } = Path.Combine(System.Windows.Forms.Application.StartupPath, "Plugins");

        public static PluginManager PreloadedPlugins
        {
            get;
            private set;
        }

        public static bool LightMode
        {
            get;
            set;
        } = false;

        public static bool LeanMode
        {
            get;
            set;
        } = false;

        public AxShockwaveFlash Client
        {
            get
            {
                return Game;
            }
        }

        /// <summary>
        /// The background the bridge shows on the Log-in, Server Selection and Loading screens: -1 is the game's own
        /// (Official Default), 0 Fabled Forest and 1 Mountains in the North. Camouflage always uses the game's own.
        /// </summary>
        public int BackgroundIndex
        {
            get
            {
                return camouflageToolStripMenuItem.Checked ? -1 : ChosenBackground;
            }
        }

        // The Game Background choice saved in Settings, kept to the backgrounds the bridge has.
        private int ChosenBackground
        {
            get
            {
                int index = AppConfig.GetInt("settings", "background", 1);
                return index >= -1 && index < BackgroundItems.Length - 1 ? index : 1;
            }
        }

        // The Game Background items in index order, starting at -1 (Official Default).
        private ToolStripMenuItem[] BackgroundItems
        {
            get
            {
                return new[] { backgroundOfficialToolStripMenuItem, backgroundFabledForestToolStripMenuItem, backgroundMountainsToolStripMenuItem };
            }
        }

        /// <summary>
        /// Adds the minimize box, system menu and sizing border to the window style (WS_MINIMIZEBOX 0x20000, WS_SYSMENU
        /// 0x80000, WS_SIZEBOX 0x40000).
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                {
                    cp.Style |= 0x20000 | 0x80000 | 0x40000;
                }
                return cp;
            }
        }

        private bool customTravel
        {
            get;
            set;
        } = true;

        private bool travelInProgress
        {
            get;
            set;
        } = false;

        #endregion

        #region Methods

        [DllImportAttribute("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        /// <summary>
        /// Private Mode needs to know when the Log-in or Server Selection screen comes up or goes; the bridge tells it
        /// through its loginScreen call.
        /// </summary>
        public void SetLoginScreenShown(bool shown)
        {
            _loginScreenShown = shown;
            UpdateCaptureAffinity();
        }

        public void ShowForm(Form form)
        {
            if (form.WindowState == FormWindowState.Minimized)
            {
                form.WindowState = FormWindowState.Normal;
                form.Show();
                form.BringToFront();
                form.Focus();
            }
            else if (form.Visible)
            {
                form.Hide();
            }
            else
            {
                form.Show();
                form.BringToFront();
                form.Focus();
            }
        }

        public void BotStateChanged(bool IsRunning)
        {
            if (IsRunning)
            {
                startToolStripMenuItem.Enabled = false;
                loadBotToolStripMenuItem.Enabled = false;
                stopToolStripMenuItem.Enabled = true;
            }
            else
            {
                startToolStripMenuItem.Enabled = BotManager.Instance.lstCommands.Items.Count > 0;
                loadBotToolStripMenuItem.Enabled = true;
                stopToolStripMenuItem.Enabled = false;
            }
        }

        public void loginBoxToggle(bool Type)
        {
            loginToolStripMenuItem.Enabled = Type;
            toolStripComboBoxLoginServer.Enabled = Type;
        }

        /// <summary>
        /// Selects the saved server in Quick Login's list without logging in to it.
        /// </summary>
        public void serverCatch()
        {
            int index = SavedServerIndex();
            if (index < toolStripComboBoxLoginServer.Items.Count)
            {
                _selectingServer = true;
                toolStripComboBoxLoginServer.SelectedIndex = index;
                _selectingServer = false;
            }
        }

        /// <summary>
        /// Where Quick Login's saved server is in its list. It is saved by name; older files saved the list position,
        /// which is still read. A name no longer listed falls back to the first server.
        /// </summary>
        private int SavedServerIndex()
        {
            string saved = AppConfig.GetString("settings", "quickLoginServer");
            int byName = toolStripComboBoxLoginServer.Items.Cast<object>().ToList().FindIndex(s => string.Equals((s as Server)?.Name, saved, StringComparison.OrdinalIgnoreCase));
            if (byName >= 0)
            {
                return byName;
            }
            return int.TryParse(saved, out int position) && position >= 0 ? position : 0;
        }

        /// <summary>
        /// Logs in to the server selected in Quick Login's list. Nothing happens when you're already on that server;
        /// otherwise it logs out first, opens the server list with the saved account if needed, and connects.
        /// </summary>
        public async Task QuickLogin()
        {
            Server server = toolStripComboBoxLoginServer.SelectedItem as Server;
            if (AutoRelogin.IsTemporarilyKicked || (Player.IsLoggedIn && server != null && string.Equals(World.ServerName(), server.Name, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }
            loginBoxToggle(false);
            login_cts = new CancellationTokenSource();
            try
            {
                if (Player.IsLoggedIn)
                {
                    Player.Logout();
                    await BotManager.Instance.ActiveBotEngine.WaitUntil(() => AutoRelogin.LoginLabel, () => !login_cts.IsCancellationRequested, 5, 1500);
                }
                if (!AutoRelogin.ServerLabel)
                {
                    AutoRelogin.LoginExecute();
                    await BotManager.Instance.ActiveBotEngine.WaitUntil(() => !AutoRelogin.IsClientLoading("Account"), () => !login_cts.IsCancellationRequested, 10, 500);
                }
                serverCatch();
                if (toolStripComboBoxLoginServer.SelectedItem is Server selected)
                {
                    await AutoRelogin.ForceLogin(selected, login_cts);
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Log("logging in with Quick Login", ex);
            }
            loginBoxToggle(true);
        }

        /// <summary>
        /// Turns the Ping Monitor on or off at once and saves it (<see cref="PingMonitor"/> does the measuring).
        /// </summary>
        public void pingMonitorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool on = !pingMonitorToolStripMenuItem.Checked;
            pingMonitorToolStripMenuItem.Checked = on;
            rtbPing.Visible = on;
            SaveSetting("pingMonitor", on);
            if (!on)
            {
                PingMonitor.Clear();
            }
        }

        public void pingMonitorToggle()
        {
            bool on = AppConfig.GetBool("settings", "pingMonitor");
            rtbPing.Visible = on;
            pingMonitorToolStripMenuItem.Checked = on;
        }

        public void Root_MenuChanged()
        {
            SetMenuVisible(!menuVisible);
        }

        /// <summary>
        /// Shows or hides the menu bar. A normal window grows or shrinks by the menu's height so the game keeps its
        /// size; a maximized one keeps its size, and so does any window when <paramref name="keepWindowSize"/> is set.
        /// </summary>
        public void SetMenuVisible(bool visible, bool keepWindowSize = false)
        {
            if (menuVisible == visible)
            {
                return;
            }
            menuVisible = visible;
            int menuHeight = panel1.Height;
            panel1.Visible = visible;
            GamePanel.Dock = visible ? DockStyle.None : DockStyle.Fill;
            if (WindowState == FormWindowState.Normal && !keepWindowSize)
            {
                ClientSize = new Size(ClientSize.Width, ClientSize.Height + (visible ? menuHeight : -menuHeight));
            }
            if (visible)
            {
                GamePanel.SetBounds(0, menuHeight, ClientSize.Width, ClientSize.Height - menuHeight);
                GamePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
            prgLoader.Top += visible ? menuHeight : -menuHeight;
        }

        // Camouflage makes the client look like the official Artix Games Launcher: no title, the launcher icon on the window
        // and tray, the game's own backgrounds (-1 in the bridge's getBackgroundIndex and setBackgroundIndex), no bot chat
        // commands and no /help lines in the chat, no Ping Indicator on Server Selection, no Game or Bot Options (greyed
        // out with a badge saying why, their choices kept for later), and no main menu. The menu holds Camouflage's own
        // toggle, so Ctrl+F12 (OnAnyKeyDown) shows and hides the menu and title together while Camouflage is on.
        public void ApplyCamouflage(bool enabled)
        {
            this.Icon = enabled ? Resources.aeIcon : defaultIcon;
            nTray.Icon = enabled ? Resources.aeIcon : defaultTrayIcon;
            nTray.Text = enabled ? "" : "Grimlite Rev";
            Flash.Call("setBackgroundIndex", BackgroundIndex);
            ChatCommand.Enabled = !enabled;
            if (enabled)
            {
                ChatCommand.HideHelpLines();
            }
            else
            {
                ChatCommand.StopHidingHelpLines();
            }
            Flash.Call("refreshServerPings", new string[0]);
            OptionsManager.Camouflaged = enabled;
            OptionsManager.Refresh();
            optionsToolStripMenuItem.Enabled = !enabled;
            ItemBadge.Camouflaged.Show(optionsToolStripMenuItem, enabled);
            BotManager.Instance.SetCamouflaged(enabled);
            _camouflageRevealed = false;
            UpdateCamouflageChrome();
        }

        /// <summary>
        /// Shows the main menu and the window title unless Camouflage hides them. While it's on, Ctrl+F12 shows them,
        /// and so does a maximized window until it's restored.
        /// </summary>
        private void UpdateCamouflageChrome(bool keepWindowSize = false)
        {
            bool shown = !camouflageToolStripMenuItem.Checked || _camouflageRevealed || WindowState == FormWindowState.Maximized;
            this.Text = shown ? "Grimlite Rev" : "";
            SetMenuVisible(shown, keepWindowSize);
        }

        /// <summary>
        /// Going into or out of maximized shows or hides Camouflage's menu and title. The window keeps its size: a
        /// restored window gets back the size it had before, which already left out the menu.
        /// </summary>
        private void Root_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                return;
            }
            bool wasMaximized = _lastWindowState == FormWindowState.Maximized;
            _lastWindowState = WindowState;
            if (wasMaximized != (WindowState == FormWindowState.Maximized) && camouflageToolStripMenuItem.Checked)
            {
                UpdateCamouflageChrome(keepWindowSize: true);
            }
        }

        public void triggerToggle()
        {
            BotManager.Instance.chkExitCombatUponStop.Checked = AppConfig.GetBool("botManager", "exitCombatUponStop");
            Travel.Instance.chkCustomHotkeys.Checked = ShortcutStore.FastTravelHotkeys;
            Travel.Instance.chkCustomChatTrigger.Checked = AppConfig.GetBool("fastTravels", "chatTrigger");
            Travel.Instance.scanCustomTravel();
            if (Travel.Instance.travels.Count > 0)
            {
                Travel.Instance.cbCustomTravels.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Ctrl+F12 shows and hides the menu and the window title while Camouflage is on. It comes through the app's keyboard hook, so it
        /// works while the game screen has focus, and it avoids Ctrl+Shift, which Windows uses to switch keyboard
        /// layouts on many PCs.
        /// </summary>
        private void OnAnyKeyDown(Keys key)
        {
            if (key == Keys.F12 && (ModifierKeys & Keys.Control) == Keys.Control && camouflageToolStripMenuItem.Checked && Hotkeys.Instance.ApplicationContainsFocus())
            {
                BeginInvoke((Action)(() =>
                {
                    _camouflageRevealed = !_camouflageRevealed;
                    UpdateCamouflageChrome();
                }));
            }
        }

        private void Root_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            this.Show();
            this.WindowState = FormWindowState.Normal;
            Hotkeys.Instance.LoadHotkeys();
            ServerDirectory.Loaded += BotManager.Instance.OnServersLoaded;
            ServerDirectory.Loaded += servers => Flash.Call("refreshServerPings", new string[0]);
            ServerDirectory.Load().Forget("loading the server list at startup");
            PingMonitor.Start();
            KeyboardHook.Instance.AnyKeyDown += OnAnyKeyDown;
            Directory.CreateDirectory(PluginsPath);
            PreloadedPlugins.LoadRange(Directory.GetFiles(PluginsPath));
            LauncherIdentity.Apply();
            InitializeGame();
            Proxy.InitializeProxyHandlers();
            Task.Factory.StartNew(Proxy.Instance.ClientExecute, TaskCreationOptions.LongRunning);
        }

        private async void Root_Shown(object sender, EventArgs e)
        {
            Program.CheckForFlashPlayer();
            await Program.CheckForLatestBuild();
        }

        private void InitializeGame()
        {
            Flash.flash?.Dispose();
            Game = new AxShockwaveFlash();
            Game.BeginInit();
            Game.Name = "Flash";
            Game.Dock = DockStyle.Fill;
            Game.TabIndex = 0;
            Game.FlashCall += Flash.ProcessFlashCall;
            Flash.SwfLoadProgress += OnLoadProgress;
            GamePanel.Controls.Add(Game);
            Game.Visible = false;
            Game.EndInit();
            Flash.flash = Game;
            byte[] swf = File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "grimlite-rev.swf"));
            using (MemoryStream stream = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(8 + swf.Length);
                writer.Write(1432769894);
                writer.Write(swf.Length);
                writer.Write(swf);
                writer.Seek(0, SeekOrigin.Begin);
                Game.OcxState = new AxHost.State(stream, 1, false, null);
            }
        }

        private void OnLoadProgress(int progress)
        {
            if (progress < prgLoader.Maximum)
            {
                prgLoader.Value = progress;
                return;
            }
            Flash.SwfLoadProgress -= OnLoadProgress;
            Game.Visible = true;
            prgLoader.Visible = false;
            RunStartupSettings().Forget("applying the startup settings");
        }

        /// <summary>
        /// Reads the Settings menu's saved choices: the Game Options, FPS Limiter, automatic Quick Login,
        /// Anti-AFK, Hide Death Ads, Game Background, Anonymous Mode and Private Mode.
        /// Each option item's handler runs as it is checked, which hands it to <see cref="OptionsManager"/>.
        /// </summary>
        private void LoadSettings()
        {
            infRangeToolStripMenuItem.Checked = AppConfig.GetBool("options", "infiniteRange");
            provokeToolStripMenuItem1.Checked = AppConfig.GetBool("options", "provokeMonsters");
            enemyMagnetToolStripMenuItem.Checked = AppConfig.GetBool("options", "enemyMagnet");
            lagKillerToolStripMenuItem.Checked = AppConfig.GetBool("options", "lagKiller");
            skipCutscenesToolStripMenuItem.Checked = AppConfig.GetBool("options", "skipCutscenes");
            walkSpeedToolStripMenuItem.Checked = AppConfig.GetBool("options", "fastWalk");
            toolStripTextBox2.Text = AppConfig.GetString("settings", "fpsLimit") ?? toolStripTextBox2.Text;
            FPSToolStripMenuItem.Checked = AppConfig.GetBool("settings", "fpsLimiter");
            quickLoginStartupToolStripMenuItem.Checked = AppConfig.GetBool("settings", "quickLoginOnStartup");
            antiAfkToolStripMenuItem.Checked = AppConfig.GetBool("options", "antiAfk");
            deathAdsHiderToolStripMenuItem.Checked = AppConfig.GetBool("options", "hideDeathAds");
            anonymousModeToolStripMenuItem.Checked = AppConfig.GetBool("options", "anonymousMode");
            OptionsManager.MenuOptions.AntiAfk = antiAfkToolStripMenuItem.Checked;
            OptionsManager.MenuOptions.HideDeathAds = deathAdsHiderToolStripMenuItem.Checked;
            OptionsManager.MenuOptions.AnonymousMode = anonymousModeToolStripMenuItem.Checked;
            OptionsManager.Refresh();
            CheckBackground(ChosenBackground);
            privateModeToolStripMenuItem.Checked = AppConfig.GetBool("settings", "privateMode");
        }

        /// <summary>
        /// Runs the Settings menu's startup choices once, when the game first reaches its login screen: FPS Limiter,
        /// then Quick Login to the saved server, picked from the server list loaded when the app opened
        /// (<see cref="ServerDirectory"/>). The Game Options are applied on every login instead
        /// (<see cref="OptionsManager.ApplyOnLogin"/>).
        /// </summary>
        private async Task RunStartupSettings()
        {
            await BotManager.Instance.ActiveBotEngine.WaitUntil(() => AutoRelogin.LoginLabel, null, 60, 1000);
            ApplyFpsLimiterIfOn();
            if (quickLoginStartupToolStripMenuItem.Checked && !Player.IsLoggedIn)
            {
                await ServerDirectory.Load();
                await QuickLogin();
            }
        }

        /// <summary>
        /// Saves a Settings menu choice to config.json's settings section, so it is restored at the next start.
        /// </summary>
        private static void SaveSetting(string key, object value)
        {
            AppConfig.Set("settings", key, value);
        }

        /// <summary>
        /// Saves a Game Option to config.json's options section.
        /// </summary>
        private static void SaveOption(string key, bool value)
        {
            AppConfig.Set("options", key, value);
        }

        /// <summary>
        /// Sends FPS Limiter's frame rate to the game when it is checked. Called once the game has loaded (its login
        /// screen) and again after each login once the world has loaded, so the limit holds in both.
        /// </summary>
        public void ApplyFpsLimiterIfOn()
        {
            if (FPSToolStripMenuItem.Checked)
            {
                ApplyFpsLimiter();
            }
        }

        /// <summary>
        /// Sends FPS Limiter's frame rate to the game while it is checked, and the game's default of 24 when it isn't,
        /// without the in-game notice that /fps and the bot's Set FPS command show.
        /// </summary>
        private void ApplyFpsLimiter()
        {
            if (FPSToolStripMenuItem.Checked)
            {
                Flash.Call("SetFPS", FPSToolStripMenuItem.DropDownItems[0].Text, false);
            }
            else
            {
                Flash.Call("SetFPS", 24, false);
            }
        }

        private void fastTravelsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(Travel.Instance);
        }

        private void loadersgrabbersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(Loaders.Instance);
        }

        private void hotkeysToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(Hotkeys.Instance);
        }

        private void pluginManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(PluginManager.Instance);
        }

        private void snifferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(PacketLogger.Instance);
        }

        private void spammerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(PacketSpammer.Instance);
        }

        private void tampererToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(PacketTamperer.Instance);
        }

        private void cbCells_Click(object sender, EventArgs e)
        {
            if (Player.IsLoggedIn)
            {
                if (cbCells.Items.Count > 0)
                {
                    cbCells.Items.Clear();
                }
                cbCells.Items.AddRange(World.Cells);
            }
        }

        private void cbPads_Click(object sender, EventArgs e)
        {
            if (Player.IsLoggedIn)
            {
                if (cbPads.Items.Count > 0)
                {
                    cbPads.Items.Clear();
                }
                List<string> pads = World.Pads ?? new List<string>();
                if (pads.Count > 0)
                {
                    cbPads.Items.AddRange(pads.ToArray());
                }
                foreach (string pad in presetPads)
                {
                    if (pads.Find((string p) => p.Equals(pad)) == null)
                    {
                        cbPads.Items.Add(pad);
                    }
                }
            }
        }

        private void cbPads_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (!cbPads.DroppedDown && !cbPads.DrawDropdownHoverOutline)
            {
                SolidBrush brush = new SolidBrush(BackColor);
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            else
            {
                e.DrawBackground();
            }
            if (cbPads.Items.Count > e.Index && e.Index > -1)
            {
                using (SolidBrush brush2 = new SolidBrush(ForeColor))
                {
                    string s = cbPads.Items[e.Index].ToString();
                    List<string> pads = World.Pads ?? new List<string>();
                    if (pads.Count > 0 && pads.Find((string p) => p.Equals(s)) != null)
                    {
                        e.Graphics.DrawString(s, e.Font, new SolidBrush(Theme.Current.Success), e.Bounds, StringFormat.GenericDefault);
                    }
                    else
                    {
                        e.Graphics.DrawString(s, e.Font, brush2, e.Bounds, StringFormat.GenericDefault);
                    }
                }
                if (cbPads.DrawDropdownHoverOutline)
                {
                    e.DrawFocusRectangle();
                }
            }
        }

        private void Root_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hotkeys.InstalledHotkeys.ForEach(delegate (Hotkey h)
            {
                h.Uninstall();
            });
            Proxy.AppClosingToken.Cancel(true);
            KeyboardHook.Instance.Dispose();
            CommandColorForm.Instance.Dispose();
            nTray.Visible = false;
            nTray.Icon.Dispose();
            nTray.Dispose();
            Process.GetCurrentProcess().Kill();
        }

        private void btnJump_Click(object sender, EventArgs e)
        {
            if (Player.IsAlive && Player.IsLoggedIn)
            {
                string Cell = (string)this.cbCells.SelectedItem;
                string Pad = (string)this.cbPads.SelectedItem;
                Player.MoveToCell(Cell ?? Player.Cell, Pad ?? Player.Pad);
            }
        }

        private void btnGetCurrentCell_Click(object sender, EventArgs e)
        {
            if (Player.IsLoggedIn)
            {
                if (cbCells.Items.Count > 0)
                {
                    cbCells.Items.Clear();
                }
                cbCells.Items.AddRange(World.Cells);
                cbCells.Text = Player.Cell;
                cbPads.Text = Player.Pad;
            }
        }

        private void cosmeticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(CosmeticForm.Instance);
        }

        private void discordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = Dialogs.Show("This opens a new tab on your default browser. Proceed?", "Discord Server", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Process.Start("https://discord.gg/NZ6vmDTu44");
            }
        }

        private void supportMeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = Dialogs.Show("This opens a new tab on your default browser. Proceed?", "Support Me!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Process.Start("https://ko-fi.com/gentleganku");
            }
        }

        private void nTray_MouseClick(object sender, MouseEventArgs e)
        {
            ShowForm(this);
        }

        private void logsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowForm(LogForm.Instance);
        }

        // Anti-AFK, Hide Death Ads and Anonymous Mode are Game Options: they apply while no bot runs, and a running bot's
        // own choices (Bot Manager > Options) take their place (OptionsManager.Refresh).
        private void antiAfkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.AntiAfk = antiAfkToolStripMenuItem.Checked;
            SaveOption("antiAfk", antiAfkToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private void deathAdsHiderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.HideDeathAds = deathAdsHiderToolStripMenuItem.Checked;
            SaveOption("hideDeathAds", deathAdsHiderToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private void anonymousModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.AnonymousMode = anonymousModeToolStripMenuItem.Checked;
            SaveOption("anonymousMode", anonymousModeToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private void privateModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveSetting("privateMode", privateModeToolStripMenuItem.Checked);
            UpdateCaptureAffinity();
        }

        /// <summary>
        /// Private Mode: while the Log-in or Server Selection screen is up, screen captures (streams, screen shares,
        /// screenshots) show the window as black, and only the person at the PC sees those screens. Captures go back to
        /// normal once those screens are gone.
        /// </summary>
        private void UpdateCaptureAffinity()
        {
            if (!IsHandleCreated)
            {
                return;
            }
            bool hidden = privateModeToolStripMenuItem.Checked && _loginScreenShown;
            if (!SetWindowDisplayAffinity(Handle, hidden ? WDA_MONITOR : WDA_NONE))
            {
                ErrorReporter.Log("changing Private Mode's screen capture setting", new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error()));
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

        /// <summary>
        /// Saves the Game Background picked in Settings and shows it at once. While Camouflage is on, the game's own
        /// background stays until Camouflage is turned off.
        /// </summary>
        private void backgroundToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int index = Array.IndexOf(BackgroundItems, sender) - 1;
            SaveSetting("background", index);
            CheckBackground(index);
            Flash.Call("setBackgroundIndex", BackgroundIndex);
        }

        private void CheckBackground(int index)
        {
            for (int i = 0; i < BackgroundItems.Length; i++)
            {
                BackgroundItems[i].Checked = i - 1 == index;
            }
        }

        private void bankToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Player.IsAlive && Player.IsLoggedIn)
            {
                Player.Bank.Show();
            }
        }

        // Reload asks the server for the whole bank again, then reads the refreshed list back from the game.
        private async void reloadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Player.IsAlive && Player.IsLoggedIn)
            {
                await Proxy.Instance.SendToServer($"%xt%zm%loadBank%{World.RoomId}%All%");
                Player.Bank.SavedItems = Flash.Call<List<InventoryItem>>("GetBankItems", new string[0]);
            }
        }

        private void infRangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.InfiniteRange = infRangeToolStripMenuItem.Checked;
            SaveOption("infiniteRange", infRangeToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private async void provokeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.ProvokeMonsters = provokeToolStripMenuItem1.Checked;
            SaveOption("provokeMonsters", provokeToolStripMenuItem1.Checked);
            OptionsManager.Refresh();
        }

        private async void provokeToolStripMenuItem1_Clicked(object sender, EventArgs e)
        {
            if (!provokeToolStripMenuItem1.Checked && (Player.CurrentState == Player.State.InCombat))
            {
                BotUtilities.MoveToSelfCell();
            }
        }

        private async void enemyMagnetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.EnemyMagnet = enemyMagnetToolStripMenuItem.Checked;
            SaveOption("enemyMagnet", enemyMagnetToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private void lagKillerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.LagKiller = lagKillerToolStripMenuItem.Checked;
            SaveOption("lagKiller", lagKillerToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private async void skipCutscenesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.SkipCutscenes = skipCutscenesToolStripMenuItem.Checked;
            SaveOption("skipCutscenes", skipCutscenesToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private void walkSpeedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OptionsManager.MenuOptions.WalkSpeed = walkSpeedToolStripMenuItem.Checked ? 40 : 8;
            SaveOption("fastWalk", walkSpeedToolStripMenuItem.Checked);
            OptionsManager.Refresh();
        }

        private void MenuMain_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HT_CAPTION, IntPtr.Zero);
            }
        }

        /// <summary>
        /// Start is only enabled while no bot runs and the command list has commands. It is checked each time the Bot
        /// menu opens, so commands added or removed anywhere, plugins included, are counted.
        /// </summary>
        private void botToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            startToolStripMenuItem.Enabled = !BotManager.Instance.ActiveBotEngine.IsRunning && BotManager.Instance.lstCommands.Items.Count > 0;
        }

        private async void startToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Player.IsAlive && Player.IsLoggedIn && BotManager.Instance.lstCommands.Items.Count > 0)
            {
                if (!BotManager.Instance.IsHandleCreated)
                {
                    ShowForm(BotManager.Instance);
                    await Task.Delay(10);
                    BotManager.Instance.Hide();
                }
                BotManager.Instance.btnBotStop.Enabled = false;
                BotManager.Instance.btnBotPause.Enabled = false;
                BotManager.Instance.CustomCommandToggle(false);
                BotManager.Instance.SelectionModeToggle(false);
                BotManager.Instance.OnBotExecute(true);
                BotManager.Instance.BotStateChanged(IsRunning: true);
                await Task.Delay(2000);
                this.BotStateChanged(IsRunning: true);
                BotManager.Instance.btnBotPause.Enabled = true;
                BotManager.Instance.btnBotStop.Enabled = true;
            }
        }

        private async void stopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BotManager.Instance.btnBotStart.Enabled = false;
            this.stopToolStripMenuItem.Enabled = false;
            BotManager.Instance.ActiveBotEngine.Stop();
            BotManager.Instance.CustomCommandToggle(true);
            BotManager.Instance.SelectionModeToggle(true);
            BotManager.Instance.BotStateChanged(IsRunning: false);
            await Task.Delay(2000);
            this.BotStateChanged(IsRunning: false);
            BotManager.Instance.UpdateStartEnabled();
        }

        private void grimliteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(AboutForm.Instance);
        }

        private void FPSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveSetting("fpsLimiter", FPSToolStripMenuItem.Checked);
            ApplyFpsLimiter();
        }

        private void toolStripTextBox2_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(toolStripTextBox2.Text, out int fps) && fps > 0)
            {
                SaveSetting("fpsLimit", fps);
                if (FPSToolStripMenuItem.Checked)
                {
                    ApplyFpsLimiter();
                }
            }
        }

        private void quickLoginStartupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveSetting("quickLoginOnStartup", quickLoginStartupToolStripMenuItem.Checked);
        }

        private void pluginAdded(object sender, ToolStripItemEventArgs e)
        {
            pluginsStrip.DropDownItems.Add(e.Item);
        }

        private void pluginRemoved(object sender, ToolStripItemEventArgs e)
        {
            pluginsStrip.DropDownItems.Remove(e.Item);
        }

        private void managerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(BotManager.Instance);
        }

        private void loadBotToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BotManager.Instance.btnLoad_Click(sender, e);
        }

        private void pluginsStrip_Click(object sender, EventArgs e)
        {
            if (!pluginsStrip.HasDropDownItems)
            {
                Dialogs.Show("No plugins were found. In order to use the plugins, you may have to load them first\r\n" +
       "from the Plugin Manager (which is in Tools' dropdown list on the main menu).", "Plugin Manager", MessageBoxIcon.Error);
            }
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuickLogin().Forget("logging in with Quick Login");
        }

        /// <summary>
        /// Choosing a server saves it and logs in to it. Selecting the saved server from code (<see cref="serverCatch"/>)
        /// doesn't log in.
        /// </summary>
        private void toolStripComboBoxLoginServer_Click(object sender, EventArgs e)
        {
            if (_selectingServer || toolStripComboBoxLoginServer.SelectedIndex == -1)
            {
                return;
            }
            SaveSetting("quickLoginServer", (toolStripComboBoxLoginServer.SelectedItem as Server)?.Name ?? "");
            QuickLogin().Forget("logging in with Quick Login");
        }

        /// <summary>
        /// Turning Camouflage on hides the menu straight away and asks whether to keep it, so a menu you can't find
        /// again never sticks: without a Yes within 10 seconds it turns back off. It is saved only once kept.
        /// </summary>
        private void camouflageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool enabled = camouflageToolStripMenuItem.Checked;
            ApplyCamouflage(enabled);
            if (enabled)
            {
                DialogResult keep = Dialogs.ShowTimed("Keep Camouflage on? It hides Grimlite Rev's main menu and window title. Without a Yes, it turns back off when the countdown ends.", "Keep Camouflage?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, 10, DialogResult.No);
                if (keep != DialogResult.Yes)
                {
                    camouflageToolStripMenuItem.Checked = false;
                    ApplyCamouflage(false);
                    return;
                }
            }
            AppConfig.Set("settings", "camouflage", enabled);
            if (enabled)
            {
                Dialogs.Show("Camouflage is on. Press Ctrl+F12 to show or hide the main menu and window title. To turn Camouflage off, show the menu and uncheck Settings > Camouflage.", "Camouflage", MessageBoxIcon.Information);
            }
        }

        private async void customTravel_KeyPress(object sender, KeyEventArgs e)
        {
            if (Travel.Instance.chkCustomHotkeys.Checked && ModifierKeys == Keys.Shift)
            {
                if (!Player.IsLoggedIn)
                {
                    return;
                }
                if (Travel.Instance.travels.Count == 0)
                {
                    Dialogs.Show(
                        "Failed to execute a Custom Travel. Please make sure that you have a pre-existing list.", "Custom Travels", MessageBoxIcon.Error);
                    return;
                }
                switch (e.KeyCode)
                {
                    case Keys.Right:
                        if (!travelInProgress)
                        {
                            World.GameMessage($"Executing the {Travel.Instance.travels[Travel.Instance.cbCustomTravels.SelectedIndex].Split('`')[0]} Travel in 2 seconds.");
                            await Task.Delay(2000);
                            if (!customTravel)
                            {
                                return;
                            }
                            Travel.Instance.executeCustomTravel();
                        }
                        break;
                    case Keys.Up:
                        if (!travelInProgress && Travel.Instance.cbCustomTravels.SelectedIndex <= (Travel.Instance.cbCustomTravels.Items.Count - 1) && Travel.Instance.cbCustomTravels.SelectedIndex >= 1)
                        {
                            travelInProgress = true;
                            Travel.Instance.cbCustomTravels.SelectedIndex = Travel.Instance.cbCustomTravels.SelectedIndex - 1;
                            string[] newTravel = Travel.Instance.travels[Travel.Instance.cbCustomTravels.SelectedIndex].Split('`');
                            World.GameMessage($"Changing the travel target to {newTravel[0]} Travel.");
                            travelInProgress = false;
                        }
                        break;
                    case Keys.Down:
                        if (!travelInProgress && Travel.Instance.cbCustomTravels.SelectedIndex < (Travel.Instance.cbCustomTravels.Items.Count - 1))
                        {
                            travelInProgress = true;
                            Travel.Instance.cbCustomTravels.SelectedIndex = Travel.Instance.cbCustomTravels.SelectedIndex + 1;
                            string[] newTravel = Travel.Instance.travels[Travel.Instance.cbCustomTravels.SelectedIndex].Split('`');
                            World.GameMessage($"Changing the travel target to {newTravel[0]} Travel.");
                            travelInProgress = false;
                        }
                        break;
                    case Keys.Left:
                        if (!travelInProgress)
                        {
                            travelInProgress = true;
                            customTravel = false;
                            World.GameMessage($"Travel execution has been canceled. Enabling the travel hotkeys back in 3 seconds.");
                            await Task.Delay(3000);
                            customTravel = true;
                            travelInProgress = false;
                            World.GameMessage($"Travel hotkeys has been enabled again.");
                        }
                        break;
                }
                e.Handled = true;
            }
        }

        #endregion
    }
}
