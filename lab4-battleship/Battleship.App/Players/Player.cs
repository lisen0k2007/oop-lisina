using Battleship.Model;

namespace Battleship.App.Players;

public abstract class Player
{
    public abstract string Name { get; }
    public abstract Task<(int x, int y)> MakeShotAsync();
    public virtual void CancelShot() { }
    public virtual void OnShotResult(ShotResult result, int x, int y) { }
}