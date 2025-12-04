using MultiViewClicker.Logic;

namespace MultiViewClicker.ConsoleUI
{
    internal class ConsoleClickerView
    {
        public static void Draw(IReadOnlyList<Clicker> clickers)
        {
            Console.Clear();

            foreach (var clicker in clickers)
            {
                Console.Write(clicker.Key + " ");

                var oldBg = Console.BackgroundColor;
                Console.BackgroundColor = clicker.Color;

                Console.Write("".PadRight(clicker.Number, ' '));

                Console.BackgroundColor = oldBg;
                Console.WriteLine();
            }
        }
    }
}
