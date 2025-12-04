using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MultiViewClicker.Logic;

namespace MultiViewClicker.WpfUI
{
    internal class MainWindow : Window
    {
        private readonly WpfClickerPresenter _presenter;
        private readonly StackPanel _rootPanel;

        public MainWindow()
        {
            Title = "Clicker WPF";
            Width = 400;
            Height = 300;

            // Enkel vertikal layout
            _rootPanel = new StackPanel();
            Content = _rootPanel;

            var board = new ClickerBoard();
            _presenter = new WpfClickerPresenter(board, _rootPanel);

            // Tegn første gang
            _presenter.Draw();

            // Tastetrykk
            KeyDown += OnKeyDown;
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            // Veldig enkel mapping: vi antar at Key-navn matcher ConsoleKey-navn
            if (Enum.TryParse<ConsoleKey>(e.Key.ToString(), out var consoleKey))
            {
                _presenter.HandleKey(consoleKey);
            }
        }
    }
}
