using System.Threading.Tasks;
using Battleship.Model;

namespace Battleship.App.Players;

public class LocalPlayer : Player
{
    private TaskCompletionSource<(int x, int y)>? _shotTcs;

    public override string Name => "Вы";

    public override Task<(int x, int y)> MakeShotAsync()
    {
        _shotTcs = new TaskCompletionSource<(int x, int y)>();
        return _shotTcs.Task;
    }

    public void SubmitShot(int x, int y) => _shotTcs?.TrySetResult((x, y));

    public override void CancelShot()
    {
        _shotTcs?.TrySetCanceled();
        _shotTcs = null;
    }
}