namespace MultiViewClicker.Logic
{
    public class ClickerBoard
    {
        private readonly Clicker[] _clickers;
        public IReadOnlyList<Clicker> Clickers => _clickers;

        public ClickerBoard()
        {
            _clickers = new Clicker[]
                {
                    new Clicker(ConsoleColor.Cyan, ConsoleKey.T),
                    new Clicker(ConsoleColor.Yellow, ConsoleKey.Y),
                    new Clicker(ConsoleColor.Blue, ConsoleKey.U),
                };
        }

        public void HandleKey(ConsoleKey key)
        {
            foreach (var c in _clickers)
            {
                if (c.Key == key)
                {
                    c.Increment();
                }
            }
        }
    }
}
