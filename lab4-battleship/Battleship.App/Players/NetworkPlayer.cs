using Battleship.App.Network;
using Battleship.Model;

namespace Battleship.App.Players;

public class NetworkPlayer : Player
{
    private readonly Connection _connection;
    public override string Name => "Соперник (сеть)";

    public NetworkPlayer(Connection connection) => _connection = connection;

    public override async Task<(int x, int y)> MakeShotAsync()
    {
        var msg = await _connection.ReceiveAsync();
        var parts = msg.Split(' ');
        if (parts.Length != 3 || parts[0] != "SHOT")
            throw new RuleException("Некорректное сообщение от соперника");
        return (int.Parse(parts[1]), int.Parse(parts[2]));
    }
}
