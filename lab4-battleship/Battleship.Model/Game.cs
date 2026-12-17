namespace Battleship.Model;

public class Game
{
    public Board Mine { get; } = new();
    public Board Enemy { get; } = new();
    public GameState State { get; private set; } = GameState.Placing;

    // myTurnFirst = false нужен клиенту сети: хост ходит первым, клиент — вторым
    public void Start(bool myTurnFirst = true)
    {
        State = myTurnFirst ? GameState.MyTurn : GameState.EnemyTurn;
    }

    // enemyDefeated нужен для сети: корабли врага не передаются, AllSunk всегда false
    public void RegisterMyShot(ShotResult result, bool enemyDefeated = false)
    {
        if (State != GameState.MyTurn)
            throw new RuleException("Сейчас не ваш ход");

        if (result == ShotResult.Miss)
            State = GameState.EnemyTurn;

        if (enemyDefeated || Enemy.AllSunk)
            State = GameState.Over;
    }

    public void ValidateMyTurn()
    {
        if (State == GameState.Placing)
            throw new RuleException("Игра ещё не начата");
        if (State == GameState.Over)
            throw new RuleException("Игра уже окончена");
        if (State != GameState.MyTurn)
            throw new RuleException("Сейчас ход соперника");
    }

    public ShotResult ReceiveEnemyShot(int x, int y)
    {
        if (State != GameState.EnemyTurn)
            throw new RuleException("Сейчас не ход соперника");

        var result = Mine.ReceiveShot(x, y);

        if (result == ShotResult.Miss)
            State = GameState.MyTurn;

        if (Mine.AllSunk)
            State = GameState.Over;

        return result;
    }
}
