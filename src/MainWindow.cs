// NauTilus Optimizer - Interfaz principal (WPF construida en codigo, sin XAML)
// Desarrollado por NauTilus Motion (https://nautilusmotion.com)

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NautilusMotion.Optimizer
{
    public class MainWindow : Window
    {
        private readonly List<Tweak> _tweaks;
        private readonly Dictionary<string, ToggleSwitch> _switches = new Dictionary<string, ToggleSwitch>();

        private ToggleSwitch _restoreSwitch;
        private Border _runButton;
        private Border _revertButton;
        private Border _rebootButton;
        private TextBlock _runLabel;
        private TextBlock _revertLabel;
        private TextBlock _statusText;
        private TextBlock _rebootNote;
        private ProgressBar _progress;
        private TextBox _log;
        private bool _running;

        // Navegacion / vistas
        private UIElement _optView;
        private UIElement _win11View;
        private Border _tabOpt, _tabWin11;
        private TextBlock _tabOptTx, _tabWin11Tx;

        // Vista Windows 11
        private Border _win11Banner;
        private TextBlock _win11Verdict;
        private StackPanel _win11List;
        private TextBlock _win11OsLine;
        private bool _win11Loaded;
        private bool _win11Running;

        public MainWindow()
        {
            _tweaks = Engine.All();

            Title = "NauTilus Optimizer";
            LoadAppIcon();
            Width = 980;
            Height = 740;
            MinWidth = 880;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.CanMinimize;
            FontFamily = Theme.Font;
            UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

            var root = new Border();
            root.CornerRadius = new CornerRadius(14);
            root.Background = Theme.WindowBg;
            root.BorderBrush = Theme.CardBorder;
            root.BorderThickness = new Thickness(1);

            var grid = new Grid();
            grid.RowDefinitions.Add(Row(GridLength.Auto));                      // barra de titulo
            grid.RowDefinitions.Add(Row(GridLength.Auto));                      // encabezado
            grid.RowDefinitions.Add(Row(GridLength.Auto));                      // pestanas
            grid.RowDefinitions.Add(Row(new GridLength(1, GridUnitType.Star))); // contenido
            grid.RowDefinitions.Add(Row(GridLength.Auto));                      // pie

            var title = BuildTitleBar();
            var hero = BuildHero();          Grid.SetRow(hero, 1);
            var nav = BuildNav();            Grid.SetRow(nav, 2);
            var content = BuildContentHost(); Grid.SetRow(content, 3);
            var foot = BuildFooter();        Grid.SetRow(foot, 4);

            grid.Children.Add(title);
            grid.Children.Add(hero);
            grid.Children.Add(nav);
            grid.Children.Add(content);
            grid.Children.Add(foot);

            root.Child = grid;
            Content = root;

            ShowView(true); // estado inicial de las pestanas
        }

        // Carga el icono incrustado para la barra de tareas y Alt+Tab.
        private void LoadAppIcon()
        {
            try
            {
                var asm = System.Reflection.Assembly.GetExecutingAssembly();
                using (var st = asm.GetManifestResourceStream("NautilusOptimizer.appicon.png"))
                    if (st != null)
                        Icon = BitmapFrame.Create(st, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
            catch { }
        }

        // ---------------------------------------------------------------
        //  Barra de titulo
        // ---------------------------------------------------------------
        private UIElement BuildTitleBar()
        {
            var bar = new Border();
            bar.Background = Brushes.Transparent;
            bar.Height = 48;
            bar.Padding = new Thickness(16, 0, 10, 0);
            bar.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed)
                    try { DragMove(); } catch { }
            };

            var g = new Grid();
            g.ColumnDefinitions.Add(Col(new GridLength(1, GridUnitType.Star)));
            g.ColumnDefinitions.Add(Col(GridLength.Auto));

            var left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            var mark = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(8), Background = Theme.AccentGradient(), VerticalAlignment = VerticalAlignment.Center };
            mark.Child = new TextBlock { Text = "N", Foreground = Theme.AccentText, FontWeight = FontWeights.Bold, FontSize = 15, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            left.Children.Add(mark);

            var name = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            name.Inlines.Add(new Run("NauTilus ") { Foreground = Theme.TitleText, FontWeight = FontWeights.SemiBold, FontSize = 15 });
            name.Inlines.Add(new Run("Motion") { Foreground = Theme.AccentBrush, FontWeight = FontWeights.SemiBold, FontSize = 15 });
            left.Children.Add(name);

            var pill = new Border { Background = Theme.Card, CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1) };
            pill.Child = new TextBlock { Text = "OPTIMIZER", Foreground = Theme.Muted, FontSize = 10, FontWeight = FontWeights.SemiBold };
            left.Children.Add(pill);

            Grid.SetColumn(left, 0);
            g.Children.Add(left);

            var btns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            btns.Children.Add(WinButton("—", delegate { WindowState = WindowState.Minimized; }, false));
            btns.Children.Add(WinButton("✕", delegate { Close(); }, true));
            Grid.SetColumn(btns, 1);
            g.Children.Add(btns);

            bar.Child = g;
            return bar;
        }

        private UIElement WinButton(string glyph, Action onClick, bool danger)
        {
            var b = new Border { Width = 34, Height = 30, CornerRadius = new CornerRadius(7), Background = Brushes.Transparent, Margin = new Thickness(2, 0, 0, 0), Cursor = Cursors.Hand };
            var tb = new TextBlock { Text = glyph, Foreground = Theme.Muted, FontSize = 13, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            b.Child = tb;
            b.MouseEnter += delegate { b.Background = danger ? Theme.Danger : Theme.Card; tb.Foreground = Brushes.White; };
            b.MouseLeave += delegate { b.Background = Brushes.Transparent; tb.Foreground = Theme.Muted; };
            b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
            b.MouseLeftButtonUp += delegate { onClick(); };
            return b;
        }

        // ---------------------------------------------------------------
        //  Encabezado
        // ---------------------------------------------------------------
        private UIElement BuildHero()
        {
            var sp = new StackPanel { Margin = new Thickness(24, 4, 24, 10) };
            sp.Children.Add(new TextBlock { Text = "Optimizador de equipos para talleres", Foreground = Theme.TitleText, FontSize = 24, FontWeight = FontWeights.Bold });
            sp.Children.Add(new TextBlock
            {
                Text = "Acelera y aligera ordenadores antiguos, repara el sistema y comprueba la compatibilidad con Windows 11.",
                Foreground = Theme.Muted,
                FontSize = 13,
                Margin = new Thickness(0, 6, 0, 0),
                TextWrapping = TextWrapping.Wrap
            });
            return sp;
        }

        // ---------------------------------------------------------------
        //  Pestanas de navegacion
        // ---------------------------------------------------------------
        private UIElement BuildNav()
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(24, 0, 24, 6) };
            _tabOpt = NavTab("Optimizacion", out _tabOptTx, delegate { ShowView(true); });
            _tabWin11 = NavTab("Compatibilidad Windows 11", out _tabWin11Tx, delegate { ShowView(false); });
            sp.Children.Add(_tabOpt);
            sp.Children.Add(_tabWin11);
            return sp;
        }

        private Border NavTab(string text, out TextBlock tx, Action onClick)
        {
            var b = new Border { CornerRadius = new CornerRadius(8), Padding = new Thickness(15, 8, 15, 8), Margin = new Thickness(0, 0, 8, 0), Cursor = Cursors.Hand, BorderThickness = new Thickness(1), BorderBrush = Theme.CardBorder, Background = Brushes.Transparent };
            tx = new TextBlock { Text = text, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Theme.Muted };
            b.Child = tx;
            b.MouseLeftButtonUp += delegate { onClick(); };
            return b;
        }

        // Solo para el modo captura de documentacion.
        public void ShowWin11ForShot() { ShowView(false); }

        private void ShowView(bool opt)
        {
            if (_optView != null) _optView.Visibility = opt ? Visibility.Visible : Visibility.Collapsed;
            if (_win11View != null) _win11View.Visibility = opt ? Visibility.Collapsed : Visibility.Visible;

            _tabOpt.Background = opt ? Theme.AccentBrush : Brushes.Transparent;
            _tabOpt.BorderBrush = opt ? Theme.AccentBrush : Theme.CardBorder;
            _tabOptTx.Foreground = opt ? Theme.AccentText : Theme.Muted;

            _tabWin11.Background = !opt ? Theme.AccentBrush : Brushes.Transparent;
            _tabWin11.BorderBrush = !opt ? Theme.AccentBrush : Theme.CardBorder;
            _tabWin11Tx.Foreground = !opt ? Theme.AccentText : Theme.Muted;

            if (!opt && !_win11Loaded)
            {
                _win11Loaded = true;
                RunWin11Check();
            }
        }

        private UIElement BuildContentHost()
        {
            var host = new Grid();
            _optView = BuildOptView();
            _win11View = BuildWin11View();
            _win11View.Visibility = Visibility.Collapsed;
            host.Children.Add(_optView);
            host.Children.Add(_win11View);
            return host;
        }

        // ---------------------------------------------------------------
        //  Vista de optimizacion
        // ---------------------------------------------------------------
        private UIElement BuildOptView()
        {
            var g = new Grid { Margin = new Thickness(16, 2, 16, 8) };
            g.ColumnDefinitions.Add(Col(new GridLength(1, GridUnitType.Star)));
            g.ColumnDefinitions.Add(Col(new GridLength(330)));
            g.RowDefinitions.Add(Row(new GridLength(1, GridUnitType.Star)));
            g.RowDefinitions.Add(Row(GridLength.Auto));

            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(8, 0, 8, 0) };
            var list = new StackPanel();
            list.Children.Add(BuildSelectToolbar());

            string currentCat = null;
            foreach (Tweak t in _tweaks)
            {
                if (t.Category != currentCat)
                {
                    currentCat = t.Category;
                    list.Children.Add(CategoryHeader(currentCat));
                }
                list.Children.Add(TweakCard(t));
            }
            scroll.Content = list;
            Grid.SetColumn(scroll, 0);
            Grid.SetRow(scroll, 0);
            g.Children.Add(scroll);

            var side = BuildSidePanel();
            Grid.SetColumn(side, 1);
            Grid.SetRow(side, 0);
            g.Children.Add(side);

            var log = BuildLog();
            Grid.SetColumn(log, 0);
            Grid.SetColumnSpan(log, 2);
            Grid.SetRow(log, 1);
            g.Children.Add(log);

            return g;
        }

        private UIElement BuildSelectToolbar()
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 0, 0, 10) };
            sp.Children.Add(LinkChip("Recomendado", delegate { ApplyPreset(2); }));
            sp.Children.Add(LinkChip("Seleccionar todo", delegate { ApplyPreset(1); }));
            sp.Children.Add(LinkChip("Ninguno", delegate { ApplyPreset(0); }));
            return sp;
        }

        private UIElement LinkChip(string text, Action onClick)
        {
            var b = new Border { Background = Theme.Card, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(11, 5, 11, 5), Margin = new Thickness(0, 0, 8, 0), Cursor = Cursors.Hand };
            b.Child = new TextBlock { Text = text, Foreground = Theme.BodyText, FontSize = 12 };
            b.MouseEnter += delegate { b.BorderBrush = Theme.AccentBrush; };
            b.MouseLeave += delegate { b.BorderBrush = Theme.CardBorder; };
            b.MouseLeftButtonUp += delegate { onClick(); };
            return b;
        }

        private void ApplyPreset(int mode)
        {
            foreach (Tweak t in _tweaks)
            {
                ToggleSwitch sw;
                if (!_switches.TryGetValue(t.Id, out sw)) continue;
                sw.IsOn = mode == 1 ? true : (mode == 0 ? false : t.DefaultOn);
            }
        }

        private UIElement CategoryHeader(string cat)
        {
            return new TextBlock { Text = cat.ToUpperInvariant(), Foreground = Theme.AccentBrush, FontSize = 11, FontWeight = FontWeights.Bold, Margin = new Thickness(8, 14, 0, 8) };
        }

        private UIElement TweakCard(Tweak t)
        {
            var card = new Border { Background = Theme.Card, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 8) };
            var g = new Grid();
            g.ColumnDefinitions.Add(Col(new GridLength(1, GridUnitType.Star)));
            g.ColumnDefinitions.Add(Col(GridLength.Auto));

            var txt = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            txt.Children.Add(new TextBlock { Text = t.Title, Foreground = Theme.TitleText, FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
            txt.Children.Add(new TextBlock { Text = t.Description, Foreground = Theme.Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
            Grid.SetColumn(txt, 0);
            g.Children.Add(txt);

            var sw = new ToggleSwitch { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) };
            sw.IsOn = t.DefaultOn;
            _switches[t.Id] = sw;
            Grid.SetColumn(sw, 1);
            g.Children.Add(sw);

            card.Child = g;
            return card;
        }

        // ---------------------------------------------------------------
        //  Panel lateral de acciones
        // ---------------------------------------------------------------
        private UIElement BuildSidePanel()
        {
            var outer = new Border { Background = Theme.Card, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16), Margin = new Thickness(8, 0, 8, 0), VerticalAlignment = VerticalAlignment.Top };
            var sp = new StackPanel();

            sp.Children.Add(new TextBlock { Text = "PANEL DE OPTIMIZACION", Foreground = Theme.AccentBrush, FontSize = 11, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 14) });

            // Boton principal
            _runButton = PrimaryButton("Optimizar ahora", out _runLabel);
            _runButton.MouseLeftButtonUp += OnOptimizeClick;
            sp.Children.Add(_runButton);

            // Punto de restauracion, junto al boton y desactivado por defecto
            var rg = new Grid { Margin = new Thickness(0, 12, 0, 0) };
            rg.ColumnDefinitions.Add(Col(new GridLength(1, GridUnitType.Star)));
            rg.ColumnDefinitions.Add(Col(GridLength.Auto));
            rg.Children.Add(new TextBlock { Text = "Crear punto de restauracion", Foreground = Theme.TitleText, FontSize = 13, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
            _restoreSwitch = new ToggleSwitch { VerticalAlignment = VerticalAlignment.Center };
            _restoreSwitch.IsOn = false; // desactivado por defecto
            Grid.SetColumn(_restoreSwitch, 1);
            rg.Children.Add(_restoreSwitch);
            sp.Children.Add(rg);
            sp.Children.Add(new TextBlock { Text = "Si lo activas, podras deshacer los cambios desde Windows.", Foreground = Theme.Muted, FontSize = 11, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 16) });

            // Boton de restaurar (reactivar) las opciones seleccionadas
            _revertButton = SecondaryButton("Restaurar valores de Windows");
            _revertLabel = (TextBlock)_revertButton.Child;
            _revertButton.Margin = new Thickness(0, 0, 0, 0);
            _revertButton.MouseLeftButtonUp += OnRevertClick;
            sp.Children.Add(_revertButton);
            sp.Children.Add(new TextBlock { Text = "Reactiva / restaura las opciones marcadas a su estado original.", Foreground = Theme.Muted, FontSize = 11, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) });

            _progress = new ProgressBar { Height = 6, Minimum = 0, Maximum = 1, Value = 0, Margin = new Thickness(0, 16, 0, 0), Background = Theme.SwitchOff, Foreground = Theme.AccentBrush, BorderThickness = new Thickness(0) };
            sp.Children.Add(_progress);

            _statusText = new TextBlock { Text = "Listo para optimizar.", Foreground = Theme.Muted, FontSize = 12, Margin = new Thickness(0, 12, 0, 0), TextWrapping = TextWrapping.Wrap };
            sp.Children.Add(_statusText);

            _rebootButton = SecondaryButton("Reiniciar ahora");
            _rebootButton.Visibility = Visibility.Collapsed;
            _rebootButton.MouseLeftButtonUp += delegate { Engine.Reboot(); };
            sp.Children.Add(_rebootButton);

            _rebootNote = new TextBlock { Text = "Si no reinicias, es posible que no se apliquen todos los cambios.", Foreground = Theme.AccentBrush, FontSize = 11, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0), Visibility = Visibility.Collapsed };
            sp.Children.Add(_rebootNote);

            outer.Child = sp;
            return outer;
        }

        private Border PrimaryButton(string text, out TextBlock label)
        {
            var b = new Border { Background = Theme.AccentGradient(), CornerRadius = new CornerRadius(9), Padding = new Thickness(0, 13, 0, 13), Cursor = Cursors.Hand };
            label = new TextBlock { Text = text, Foreground = Theme.AccentText, FontSize = 14, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center };
            b.Child = label;
            b.MouseEnter += delegate { if (_running) return; b.Opacity = 0.9; };
            b.MouseLeave += delegate { b.Opacity = 1.0; };
            return b;
        }

        private Border SecondaryButton(string text)
        {
            var b = new Border { Background = Brushes.Transparent, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(0, 11, 0, 11), Margin = new Thickness(0, 10, 0, 0), Cursor = Cursors.Hand };
            var tb = new TextBlock { Text = text, Foreground = Theme.BodyText, FontSize = 13, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center };
            b.Child = tb;
            b.MouseEnter += delegate { b.BorderBrush = Theme.AccentBrush; tb.Foreground = Theme.TitleText; };
            b.MouseLeave += delegate { b.BorderBrush = Theme.CardBorder; tb.Foreground = Theme.BodyText; };
            return b;
        }

        // ---------------------------------------------------------------
        //  Registro
        // ---------------------------------------------------------------
        private UIElement BuildLog()
        {
            var b = new Border { Background = Theme.LogBg, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Margin = new Thickness(8, 6, 8, 0), Padding = new Thickness(12, 8, 12, 10), Height = 126 };
            var g = new Grid();
            g.RowDefinitions.Add(Row(GridLength.Auto));
            g.RowDefinitions.Add(Row(new GridLength(1, GridUnitType.Star)));
            g.Children.Add(new TextBlock { Text = "REGISTRO", Foreground = Theme.Muted, FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 6) });

            var sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _log = new TextBox
            {
                IsReadOnly = true,
                Background = Brushes.Transparent,
                Foreground = Theme.BodyText,
                BorderThickness = new Thickness(0),
                FontFamily = Theme.Mono,
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Text = "Esperando..."
            };
            sv.Content = _log;
            Grid.SetRow(sv, 1);
            g.Children.Add(sv);
            b.Child = g;
            return b;
        }

        // ---------------------------------------------------------------
        //  Vista de compatibilidad con Windows 11
        // ---------------------------------------------------------------
        private UIElement BuildWin11View()
        {
            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(24, 2, 24, 10) };
            var sp = new StackPanel();

            _win11Banner = new Border { CornerRadius = new CornerRadius(12), Padding = new Thickness(18, 16, 18, 16), Margin = new Thickness(0, 0, 0, 14), BorderThickness = new Thickness(1), BorderBrush = Theme.CardBorder, Background = Theme.Card };
            _win11Verdict = new TextBlock { Text = "Comprobando requisitos de Windows 11...", Foreground = Theme.TitleText, FontSize = 17, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap };
            _win11Banner.Child = _win11Verdict;
            sp.Children.Add(_win11Banner);

            sp.Children.Add(new TextBlock
            {
                Text = "Comprobacion de los requisitos minimos oficiales de Windows 11. Nota: la generacion exacta del procesador no se verifica; Microsoft puede exigir un modelo de CPU concreto.",
                Foreground = Theme.Muted,
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2, 0, 0, 14)
            });

            _win11List = new StackPanel();
            sp.Children.Add(_win11List);

            var recheck = SecondaryButton("Volver a comprobar");
            recheck.HorizontalAlignment = HorizontalAlignment.Left;
            recheck.Padding = new Thickness(18, 9, 18, 9);
            recheck.Margin = new Thickness(0, 8, 0, 0);
            recheck.MouseLeftButtonUp += delegate { if (!_win11Running) RunWin11Check(); };
            sp.Children.Add(recheck);

            _win11OsLine = new TextBlock { Foreground = Theme.Footer, FontSize = 11, Margin = new Thickness(2, 14, 0, 4) };
            sp.Children.Add(_win11OsLine);

            scroll.Content = sp;
            return scroll;
        }

        private void RunWin11Check()
        {
            _win11Running = true;
            _win11Verdict.Text = "Comprobando requisitos de Windows 11...";
            _win11Verdict.Foreground = Theme.TitleText;
            _win11Banner.BorderBrush = Theme.CardBorder;
            _win11List.Children.Clear();
            _win11OsLine.Text = "";

            var th = new Thread(delegate()
            {
                Win11Report rep = null;
                try { rep = Engine.CheckWin11(); }
                catch { }
                Dispatcher.BeginInvoke((Action)delegate { FillWin11(rep); _win11Running = false; });
            });
            th.IsBackground = true;
            th.Start();
        }

        private void FillWin11(Win11Report rep)
        {
            if (rep == null)
            {
                _win11Verdict.Text = "No se pudo completar la comprobacion.";
                return;
            }

            _win11Verdict.Text = rep.Verdict;
            if (rep.Level == 1)
            {
                _win11Verdict.Foreground = Theme.TitleText;
                _win11Banner.BorderBrush = Theme.CardBorder;
            }
            else if (rep.Level == 2)
            {
                _win11Verdict.Foreground = Theme.TitleText;
                _win11Banner.BorderBrush = Theme.AccentBrush;
            }
            else
            {
                _win11Verdict.Foreground = Theme.AccentBrush;
                _win11Banner.BorderBrush = Theme.AccentBrush;
            }

            foreach (Win11Item it in rep.Items)
                _win11List.Children.Add(Win11Row(it));

            if (!string.IsNullOrEmpty(rep.CurrentOs))
                _win11OsLine.Text = "Sistema actual: " + rep.CurrentOs;
        }

        private UIElement Win11Row(Win11Item it)
        {
            var card = new Border { Background = Theme.Card, BorderBrush = Theme.CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 8) };
            var g = new Grid();
            g.ColumnDefinitions.Add(Col(GridLength.Auto));
            g.ColumnDefinitions.Add(Col(new GridLength(1, GridUnitType.Star)));

            var badge = StatusBadge(it.State);
            badge.VerticalAlignment = VerticalAlignment.Center;
            badge.Margin = new Thickness(0, 0, 14, 0);
            Grid.SetColumn(badge, 0);
            g.Children.Add(badge);

            var txt = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            txt.Children.Add(new TextBlock { Text = it.Name, Foreground = Theme.TitleText, FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
            txt.Children.Add(new TextBlock { Text = it.Detail, Foreground = Theme.Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
            Grid.SetColumn(txt, 1);
            g.Children.Add(txt);

            card.Child = g;
            return card;
        }

        private Border StatusBadge(int state)
        {
            var b = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), BorderThickness = new Thickness(1), Background = Brushes.Transparent };
            string glyph;
            Brush fg;
            if (state == 1) { glyph = "✓"; fg = Theme.TitleText; b.BorderBrush = Theme.Muted; }
            else if (state == 2) { glyph = "!"; fg = Theme.AccentBrush; b.BorderBrush = Theme.AccentBrush; }
            else { glyph = "✕"; fg = Theme.AccentBrush; b.BorderBrush = Theme.AccentBrush; }
            b.Child = new TextBlock { Text = glyph, Foreground = fg, FontSize = 13, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            return b;
        }

        // ---------------------------------------------------------------
        //  Pie
        // ---------------------------------------------------------------
        private UIElement BuildFooter()
        {
            var g = new Grid { Margin = new Thickness(24, 6, 24, 16) };
            g.ColumnDefinitions.Add(Col(new GridLength(1, GridUnitType.Star)));
            g.ColumnDefinitions.Add(Col(GridLength.Auto));

            var left = new TextBlock { FontSize = 11, VerticalAlignment = VerticalAlignment.Center };
            left.Inlines.Add(new Run("Desarrollado por ") { Foreground = Theme.Footer });
            left.Inlines.Add(new Run("NauTilus Motion") { Foreground = Theme.BodyText, FontWeight = FontWeights.SemiBold });
            left.Inlines.Add(new Run("  -  Codigo abierto  -  Licencia MIT") { Foreground = Theme.Footer });
            Grid.SetColumn(left, 0);
            g.Children.Add(left);

            var link = new TextBlock { Text = "nautilusmotion.com", Foreground = Theme.AccentBrush, FontSize = 11, VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand };
            link.MouseLeftButtonUp += delegate { try { Process.Start("https://nautilusmotion.com"); } catch { } };
            Grid.SetColumn(link, 1);
            g.Children.Add(link);

            return g;
        }

        // ---------------------------------------------------------------
        //  Ejecucion de la optimizacion
        // ---------------------------------------------------------------
        private void OnOptimizeClick(object sender, MouseButtonEventArgs e) { StartBatch(false); }
        private void OnRevertClick(object sender, MouseButtonEventArgs e) { StartBatch(true); }

        private void StartBatch(bool revert)
        {
            if (_running) return;

            var selected = new List<Tweak>();
            foreach (Tweak t in _tweaks)
            {
                ToggleSwitch sw;
                if (!_switches.TryGetValue(t.Id, out sw) || !sw.IsOn) continue;
                if (revert && t.Revert == null) continue; // limpieza/reparacion no son reversibles
                selected.Add(t);
            }
            if (selected.Count == 0)
            {
                SetStatus(revert ? "Ninguna opcion marcada se puede restaurar." : "Selecciona al menos una optimizacion.");
                return;
            }

            bool restore = _restoreSwitch.IsOn;
            _running = true;
            SetButtonsEnabled(false);
            _runLabel.Text = revert ? "Optimizar ahora" : "Optimizando...";
            _revertLabel.Text = revert ? "Restaurando..." : "Restaurar valores de Windows";
            _rebootButton.Visibility = Visibility.Collapsed;
            _rebootNote.Visibility = Visibility.Collapsed;
            _log.Clear();
            _progress.Value = 0;
            _progress.Maximum = selected.Count + (restore ? 1 : 0);

            var th = new Thread(delegate() { RunBatch(selected, restore, revert); });
            th.IsBackground = true;
            th.Start();
        }

        private void RunBatch(List<Tweak> selected, bool restore, bool revert)
        {
            var ctx = new TweakContext(Log);
            try
            {
                Log((revert ? "Iniciando restauracion - " : "Iniciando optimizacion - ") + selected.Count + " tareas.", LogKind.Info);

                if (restore)
                {
                    Engine.CreateRestorePoint(ctx);
                    Bump();
                }

                foreach (Tweak t in selected)
                {
                    ctx.Step(t.Title);
                    try { if (revert) t.Revert(ctx); else t.Apply(ctx); }
                    catch (Exception ex) { ctx.Warn(t.Title + ": " + ex.Message); }
                    Bump();
                }

                Log((revert ? "Restauracion completada." : "Optimizacion completada.") + " Reinicia el equipo para aplicar todos los cambios.", LogKind.Ok);
                Dispatcher.BeginInvoke((Action)delegate
                {
                    SetStatus(revert ? "Restauracion completada. Conviene reiniciar." : "Optimizacion completada. Conviene reiniciar.");
                    _rebootButton.Visibility = Visibility.Visible;
                    _rebootNote.Visibility = Visibility.Visible;
                });
            }
            catch (Exception ex)
            {
                Log("Error: " + ex.Message, LogKind.Warn);
            }
            finally
            {
                Dispatcher.BeginInvoke((Action)delegate
                {
                    _running = false;
                    SetButtonsEnabled(true);
                    _runLabel.Text = "Optimizar ahora";
                    _revertLabel.Text = "Restaurar valores de Windows";
                });
            }
        }

        private void SetButtonsEnabled(bool enabled)
        {
            _runButton.IsHitTestVisible = enabled;
            _revertButton.IsHitTestVisible = enabled;
            _runButton.Opacity = enabled ? 1.0 : 0.55;
            _revertButton.Opacity = enabled ? 1.0 : 0.55;
        }

        private void Bump()
        {
            Dispatcher.BeginInvoke((Action)delegate
            {
                if (_progress.Value < _progress.Maximum)
                    _progress.Value += 1;
            });
        }

        private void Log(string msg, LogKind kind)
        {
            Dispatcher.BeginInvoke((Action)delegate
            {
                string prefix;
                switch (kind)
                {
                    case LogKind.Step: prefix = "> "; break;
                    case LogKind.Ok:   prefix = "    [OK] "; break;
                    case LogKind.Warn: prefix = "    [!] "; break;
                    default:           prefix = ""; break;
                }
                if (_log.Text == "Esperando...") _log.Text = "";
                _log.AppendText(prefix + msg + Environment.NewLine);
                _log.ScrollToEnd();
                if (kind == LogKind.Step) SetStatus(msg);
            });
        }

        private void SetStatus(string s)
        {
            _statusText.Text = s;
        }

        // ---------------------------------------------------------------
        //  Ayudas de layout
        // ---------------------------------------------------------------
        private static RowDefinition Row(GridLength h) { return new RowDefinition { Height = h }; }
        private static ColumnDefinition Col(GridLength w) { return new ColumnDefinition { Width = w }; }
    }
}
