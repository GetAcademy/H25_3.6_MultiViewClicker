using MultiViewClicker.Logic;
using System.Windows.Controls;
using System.Windows.Media;

namespace MultiViewClicker.WpfUI
{
    internal class WpfClickerPresenter
    {
        private readonly ClickerBoard _board;
        private readonly StackPanel _rootPanel;

        // Vi holder på referanser til "bar" og "tall"-tekst per clicker
        private readonly Dictionary<Clicker, (Border bar, TextBlock number)> _controls
            = new Dictionary<Clicker, (Border, TextBlock)>();

        public WpfClickerPresenter(ClickerBoard board, StackPanel rootPanel)
        {
            _board = board;
            _rootPanel = rootPanel;
        }

        public void Draw()
        {
            _rootPanel.Children.Clear();
            _controls.Clear();

            foreach (var clicker in _board.Clickers)
            {
                var row = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new System.Windows.Thickness(4)
                };

                var keyText = new TextBlock
                {
                    Text = clicker.Key.ToString(),
                    Width = 30
                };

                var bar = new Border
                {
                    Background = ToBrush(clicker.Color),
                    Height = 20,
                    Width = clicker.Number * 10, // 10 px per klikk, f.eks.
                    Margin = new System.Windows.Thickness(4, 0, 4, 0)
                };

                var numberText = new TextBlock
                {
                    Text = clicker.Number.ToString(),
                    Width = 40
                };

                row.Children.Add(keyText);
                row.Children.Add(bar);
                row.Children.Add(numberText);

                _rootPanel.Children.Add(row);

                _controls[clicker] = (bar, numberText);
            }
        }

        public void HandleKey(ConsoleKey key)
        {
            _board.HandleKey(key);
            UpdateView();
        }

        private void UpdateView()
        {
            foreach (var clicker in _board.Clickers)
            {
                var (bar, numberText) = _controls[clicker];
                bar.Width = clicker.Number * 10;
                numberText.Text = clicker.Number.ToString();
            }
        }

        private Brush ToBrush(ConsoleColor color)
        {
            return color switch
            {
                ConsoleColor.Cyan => Brushes.Cyan,
                ConsoleColor.Yellow => Brushes.Yellow,
                ConsoleColor.Blue => Brushes.Blue,
                _ => Brushes.Gray
            };
        }
    }
}

