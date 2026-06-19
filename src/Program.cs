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
                bool win11 = args.Length >= 3 && args[2] == "win11";
                RenderShot(args[1], win11);
                return;
            }

            // Evita varias instancias a la vez
            bool isNew;
            _mutex = new Mutex(true, "NautilusMotion.Optimizer.SingleInstance", out isNew);
            if (!isNew)
                return;

            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnMainWindowClose;

            // Si algo falla de forma inesperada, lo mostramos en lugar de cerrar en silencio
            app.DispatcherUnhandledException += delegate(object s, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
            {
                MessageBox.Show("Se ha producido un error:\n\n" + e.Exception.Message,
                    "NauTilus Optimizer", MessageBoxButton.OK, MessageBoxImage.Warning);
                e.Handled = true;
            };

            var window = new MainWindow();
            app.Run(window);

            GC.KeepAlive(_mutex);
        }

        // Renderiza la ventana fuera de pantalla y la guarda como PNG (solo documentacion).
        private static void RenderShot(string path, bool win11)
        {
            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var w = new MainWindow();
            w.WindowStartupLocation = WindowStartupLocation.Manual;
            w.Left = -12000;
            w.Top = -12000;
            w.ShowInTaskbar = false;
            w.Loaded += delegate
            {
                if (win11) w.ShowWin11ForShot();
                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(win11 ? 9000 : 350) };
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
