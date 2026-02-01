using ConsoleGameFramework;
using ConsoleGameFramework.Viewport;
using Sudoku.Domain;
using Sudoku.Infrastructure.Generators;
using Sudoku.Presentation.Game;


Sudoku.Domain.Sudoku sudoku = new ();
ISudokuBoardGenerator sudokuGenerator = new RandomSudokuBoardGenerator(null);
sudoku.LoadGame(new SudokuState(sudokuGenerator.Generate()));

new Application(new ConsoleViewport())
    .RegisterScreens(sf =>
    {
        sf.Register<GameScreen>(viewport => new GameScreen(viewport, sudoku));
    })
    .CurrentScreen<GameScreen>()
    .Run();