using Battleship.Model;
using Xunit;

namespace Battleship.Tests;

public class BoardTests
{
    [Fact]
    public void CanPlace_RejectsOutOfBounds()
    {
        // Проверяем, что нельзя поставить корабль за границу поля
        var board = new Board();
        Assert.False(board.CanPlace(8, 0, 4, true));   // 8 + 4 = 12 (за границей)
        Assert.False(board.CanPlace(0, 8, 4, false));
    }

    [Fact]
    public void CanPlace_RejectsDiagonalTouch()
    {
        // Корабли не должны касаться даже углами!
        var board = new Board();
        board.PlaceShip(0, 0, 1, true);          // Ставим 1-палубный в (0,0)

        Assert.False(board.CanPlace(1, 1, 1, true)); // Пытаемся поставить по диагонали (должно быть нельзя)
        Assert.True(board.CanPlace(2, 0, 1, true));  // Через одну клетку можно
    }

    [Fact]
    public void CanPlace_RejectsOverlap()
    {
        // Корабли не должны накладываться друг на друга
        var board = new Board();
        board.PlaceShip(0, 0, 3, true);
        Assert.False(board.CanPlace(1, 0, 2, true));
    }

    [Fact]
    public void ReceiveShot_MissAndHitAndSunk()
    {
        // Проверяем выстрелы: мимо, ранил, убил
        var board = new Board();
        board.PlaceShip(0, 0, 2, true); // 2-палубный в (0,0) и (1,0)

        Assert.Equal(ShotResult.Miss, board.ReceiveShot(5, 5)); // Мимо
        Assert.Equal(ShotResult.Hit, board.ReceiveShot(0, 0));  // Ранил
        Assert.Equal(ShotResult.Sunk, board.ReceiveShot(1, 0)); // Убил
    }

    [Fact]
    public void ReceiveShot_RejectsRepeat()
    {
        // Нельзя стрелять дважды в одну и ту же клетку
        var board = new Board();
        board.PlaceShip(0, 0, 1, true);
        board.ReceiveShot(0, 0);
        Assert.Throws<RuleException>(() => board.ReceiveShot(0, 0));
    }
}

public class GameTests
{
    [Fact]
    public void Turn_SwitchesOnMiss()
    {
        // При промахе ход переходит врагу
        var game = new Game();
        game.Start();
        Assert.Equal(GameState.MyTurn, game.State);

        game.RegisterMyShot(ShotResult.Miss);
        Assert.Equal(GameState.EnemyTurn, game.State);
    }

    [Fact]
    public void Turn_KeepsOnHit()
    {
        // При попадании мы ходим еще раз
        var game = new Game();
        game.Start();

        game.RegisterMyShot(ShotResult.Hit);
        Assert.Equal(GameState.MyTurn, game.State);
    }
}