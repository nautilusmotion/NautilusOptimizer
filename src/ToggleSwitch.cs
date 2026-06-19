// NauTilus Optimizer - Interruptor (toggle) personalizado al estilo de la marca

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace NautilusMotion.Optimizer
{
    public class ToggleSwitch : Border
    {
        private readonly Border _thumb;
        private readonly TranslateTransform _move;
        private bool _isOn;

        public event EventHandler Toggled;

        public ToggleSwitch()
        {
            Width = 44;
            Height = 24;
            CornerRadius = new CornerRadius(12);
            Background = Theme.SwitchOff;
            Cursor = Cursors.Hand;
            SnapsToDevicePixels = true;

            _move = new TranslateTransform(0, 0);
            _thumb = new Border();
            _thumb.Width = 18;
            _thumb.Height = 18;
            _thumb.CornerRadius = new CornerRadius(9);
            _thumb.Background = Brushes.White;
            _thumb.HorizontalAlignment = HorizontalAlignment.Left;
            _thumb.VerticalAlignment = VerticalAlignment.Center;
            _thumb.Margin = new Thickness(3, 0, 0, 0);
            _thumb.RenderTransform = _move;

            var host = new Grid();
            host.Children.Add(_thumb);
            Child = host;

            MouseLeftButtonUp += delegate { SetState(!_isOn, true); };
        }

        public bool IsOn
        {
            get { return _isOn; }
            set { SetState(value, false); }
        }

        private void SetState(bool on, bool raise)
        {
            _isOn = on;
            Background = on ? Theme.AccentBrush : Theme.SwitchOff;

            var anim = new DoubleAnimation(on ? 20.0 : 0.0, TimeSpan.FromMilliseconds(140));
            anim.EasingFunction = new CubicEase();
            _move.BeginAnimation(TranslateTransform.XProperty, anim);

            if (raise && Toggled != null)
                Toggled(this, EventArgs.Empty);
        }
    }
}
