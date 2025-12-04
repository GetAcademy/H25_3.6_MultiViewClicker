using MultiViewClicker.ConsoleUI;
using MultiViewClicker.Logic;

var board = new ClickerBoard();
var presenter = new ConsoleClickerPresenter(board);
presenter.Run();