using System.Windows;
using System.Collections.Generic;
using LiteFences.Models;
using LiteFences.Services;

namespace LiteFences
{
    public partial class App : System.Windows.Application
    {
        public List<MainWindow> OpenFences { get; private set; } = new List<MainWindow>();
        private System.Windows.Forms.NotifyIcon _notifyIcon;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Prevent auto-shutdown when main window closes
            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            SetupTrayIcon();

            var configs = ConfigService.LoadConfig();
            if (configs == null || configs.Count == 0)
            {
                // First Run: Create Default
                CreateNewFence(@"C:\Users\Public\Documents");
            }
            else
            {
                foreach (var cfg in configs)
                {
                    CreateNewFence(null, cfg);
                }
            }
        }

        public void CreateNewFence(string path = null, FenceConfig existingConfig = null)
        {
            var fence = new MainWindow();
            
            if (existingConfig != null)
            {
                fence.Config = existingConfig;
            }
            else if (path != null)
            {
                fence.Config = new FenceConfig { DirectoryPath = path };
            }
            
            fence.Show();
            OpenFences.Add(fence);
        }

        public bool AreFencesLocked { get; private set; } = false;

        private void SetupTrayIcon()
        {
            _notifyIcon = new System.Windows.Forms.NotifyIcon();
            
            // Use ProcessPath for single-file apps (works in .NET 6+)
            string? exePath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(exePath) && System.IO.File.Exists(exePath))
            {
                _notifyIcon.Icon = System.Drawing.Icon.ExtractAssociatedIcon(exePath);
            }
            else
            {
                // Fallback: use system application icon
                _notifyIcon.Icon = System.Drawing.SystemIcons.Application;
            }
            
            _notifyIcon.Visible = true;
            _notifyIcon.Text = "Neatarea";
            
            var contextMenu = new System.Windows.Forms.ContextMenuStrip();
            
            contextMenu.Items.Add("Nueva Valla", null, (s, e) => {
                CreateNewFence(@"C:\Users\Public\Documents");
            });

            var lockItem = contextMenu.Items.Add("Bloquear Vallas");
            lockItem.Click += (s, e) => {
                AreFencesLocked = !AreFencesLocked;
                (s as System.Windows.Forms.ToolStripItem).Text = AreFencesLocked ? "Desbloquear Vallas" : "Bloquear Vallas";
                foreach(var f in OpenFences) f.UpdateLockState(AreFencesLocked);
            };

            contextMenu.Items.Add("Administrar Vallas", null, (s, e) => {
                var settings = new SettingsWindow();
                settings.ShowDialog();
            });

             contextMenu.Items.Add("Guardar Todo", null, (s, e) => {
                SaveAll();
            });
            
            contextMenu.Items.Add("-");

            contextMenu.Items.Add("Salir", null, (s, e) => {
                SaveAll();
                _notifyIcon.Visible = false;
                this.Shutdown();
            });
            
            _notifyIcon.ContextMenuStrip = contextMenu;
        }

        public void SaveAll()
        {
            var list = new List<FenceConfig>();
            foreach(var fence in OpenFences)
            {
                // Force sync valid state
                fence.SyncConfigState(); 
                list.Add(fence.Config);
            }
            ConfigService.SaveConfig(list);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _notifyIcon?.Dispose();
            base.OnExit(e);
        }
    }
}
