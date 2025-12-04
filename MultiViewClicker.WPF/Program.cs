namespace MultiViewClicker.WpfUI
{
    internal class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            var app = new System.Windows.Application();
            var mainWindow = new MainWindow();
            app.Run(mainWindow);
        }
    }
}
