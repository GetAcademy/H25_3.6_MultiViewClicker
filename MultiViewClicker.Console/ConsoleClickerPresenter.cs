using MultiViewClicker.Logic;

namespace MultiViewClicker.ConsoleUI
{
    internal class ConsoleClickerPresenter
    {
        private readonly ClickerBoard _board;

        public ConsoleClickerPresenter(ClickerBoard board)
        {
            _board = board;
        }

        public void Run()
        {
            while (true)
            {
                Draw();
                var keyInfo = Console.ReadKey(true);
                _board.HandleKey(keyInfo.Key);
            }
        }

        private void Draw()
        {
            ConsoleClickerView.Draw(_board.Clickers);
        }
    }
}
