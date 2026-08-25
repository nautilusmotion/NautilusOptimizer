// NauTilus Optimizer - Punto de entrada
// Desarrollado por NauTilus Motion (https://nautilusmotion.com)
// Codigo abierto - Licencia MIT

using System;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace NautilusMotion.Optimizer
{
    public static class Program
    {
        private static Mutex _mutex;

        [STAThread]
        public static void Main(string[] args)
        {
            // Modo interno de captura de pantalla (para documentacion). No modifica el sistema.
            if (args != null && args.Length >= 2 && args[0] == "--shot")
            {
                bool win11 = false;
                bool picker = false;
                bool sys = false;
                for (int i = 2; i < args.Length; i++)
                {
                    if (args[i] == "win11") win11 = true;
                    else if (args[i] == "picker") picker = true;
                    else if (args[i] == "sys") sys = true;
                    else SetLangFromCode(args[i]);
                }
                RenderShot(args[1], win11, picker, sys);
                return;
            }

            // Evita varias instancias a la vez
            bool isNew;
            _mutex = new Mutex(true, "NautilusMotion.Optimizer.SingleInstance", out isNew);
            if (!isNew)
                return;

            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnLastWindowClose;

            app.DispatcherUnhandledException += delegate(object s, DispatcherUnhandledExceptionEventArgs e)
            {
                MessageBox.Show("An unexpected error occurred:\n\n" + e.Exception.Message,
                    "NauTilus Optimizer", MessageBoxButton.OK, MessageBoxImage.Warning);
                e.Handled = true;
            };

            // Primero el selector de idioma; al elegir, abre la ventana principal.
            var startWindow = new LanguageWindow();
            app.Run(startWindow);

            GC.KeepAlive(_mutex);
        }

        private static void SetLangFromCode(string code)
        {
            switch (code)
            {
                case "en": Loc.Current = Lang.En; break;
                case "es": Loc.Current = Lang.Es; break;
                case "ru": Loc.Current = Lang.Ru; break;
                case "fr": Loc.Current = Lang.Fr; break;
                case "de": Loc.Current = Lang.De; break;
                case "pt": Loc.Current = Lang.Pt; break;
            }
        }

        // Renderiza la ventana fuera de pantalla y la guarda como PNG (solo documentacion).
        private static void RenderShot(string path, bool win11, bool picker, bool sys)
        {
            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            Window w = picker ? (Window)new LanguageWindow() : new MainWindow();
            w.WindowStartupLocation = WindowStartupLocation.Manual;
            w.Left = -12000;
            w.Top = -12000;
            w.ShowInTaskbar = false;
            w.Loaded += delegate
            {
                if (win11 && w is MainWindow) ((MainWindow)w).ShowWin11ForShot();
                if (sys && w is MainWindow) ((MainWindow)w).ShowSysForShot();
                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds((win11 || sys) ? 9000 : 350) };
                timer.Tick += delegate
                {
                    timer.Stop();
                    try
                    {
                        int width = (int)Math.Ceiling(w.ActualWidth);
                        int height = (int)Math.Ceiling(w.ActualHeight);
                        var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
                        rtb.Render(w);
                        var enc = new PngBitmapEncoder();
                        enc.Frames.Add(BitmapFrame.Create(rtb));
                        using (var fs = File.Create(path))
                            enc.Save(fs);
                    }
                    catch { }
                    app.Shutdown();
                };
                timer.Start();
            };
            w.Show();
            app.Run();
        }
    }
}
