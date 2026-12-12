namespace Battleship.Model;

public class Game
{
    public Board Mine { get; } = new();
    public Board Enemy { get; } = new();
    public GameState State { get; private set; } = GameState.Placing;

    // Начинаем игру после расстановки
    public void Start()
    {
        State = GameState.MyTurn;
    }

    // Вызывается, когда МЫ стреляем (результат приходит с сервера/сети)
    public void RegisterMyShot(ShotResult result)
    {
        if (State != GameState.MyTurn)
            throw new RuleException("Сейчас не ваш ход");

        // Если промахнулись — ход переходит врагу. Если попали — ходим еще раз.
        if (result == ShotResult.Miss)
            State = GameState.EnemyTurn;
    }

    // Вызывается, когда ВРАГ стреляет по нашему полю
    public ShotResult ReceiveEnemyShot(int x, int y)
    {
        if (State != GameState.EnemyTurn)
            throw new RuleException("Сейчас не ход соперника");

        var result = Mine.ReceiveShot(x, y);

        // Если враг промахнулся — ход переходит нам
        if (result == ShotResult.Miss)
            State = GameState.MyTurn;

        // Если наши корабли все потоплены — игра окончена
        if (Mine.AllSunk)
            State = GameState.Over;

        return result;
    }
}