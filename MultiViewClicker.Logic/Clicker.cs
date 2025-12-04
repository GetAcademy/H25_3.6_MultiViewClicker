namespace MultiViewClicker.Logic
{
    public class Clicker
    {
        public ConsoleKey Key { get; }
        public ConsoleColor Color { get; }
        public int Number { get; private set; }

        public Clicker(ConsoleColor color, ConsoleKey key)
        {
            Color = color;
            Key = key;
            Number = 0;
        }

        public void Increment()
        {
            Number++;
        }
    }
}
