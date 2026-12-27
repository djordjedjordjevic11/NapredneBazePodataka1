
using Microsoft.AspNetCore.SignalR;
using NapredneBazePodataka1.Services;

namespace NapredneBazePodataka1.Hubs;

public class GameHub : Hub
{
    private readonly AuthService _authService;
    private readonly GameService _gameService;

    public GameHub(
        AuthService authService,
        GameService gameService)
    {
        _authService = authService;
        _gameService = gameService;
    }

    public override async Task OnConnectedAsync()
    {
        try
        {
            Console.WriteLine("SIGNALR: OnConnectedAsync pozvan!");

            var httpContext = Context.GetHttpContext();

            var token = httpContext?
                .Request.Query["access_token"].ToString();

            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("SIGNALR: Token nedostaje!");
                Context.Abort();
                return;
            }

            var user = await _authService.GetUserByTokenAsync(token);

            if (user == null)
            {
                Console.WriteLine("SIGNALR: Korisnik nije pronađen!");
                Context.Abort();
                return;
            }

            Console.WriteLine($"SIGNALR USER: {user.ID}");

            // Svaki korisnik ulazi u Lobby grupu
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                "lobby"
            );

            Console.WriteLine("SIGNALR: Korisnik dodat u Lobby grupu!");

            // Provera da li se korisnik povezuje iz konkretne partije
            var gameIDValue = httpContext?
                .Request.Query["gameID"].ToString();

            if (!string.IsNullOrEmpty(gameIDValue))
            {
                if (!int.TryParse(gameIDValue, out int gameID))
                {
                    Console.WriteLine("SIGNALR: Neispravan GameID!");
                    Context.Abort();
                    return;
                }

                bool isPlayer = await _gameService.IsPlayerInGameAsync(
                    gameID,
                    user.ID
                );

                if (!isPlayer)
                {
                    Console.WriteLine("SIGNALR: Korisnik nije član partije!");
                    Context.Abort();
                    return;
                }

                await Groups.AddToGroupAsync(
                    Context.ConnectionId,
                    $"game_{gameID}"
                );

                Console.WriteLine(
                    $"SIGNALR: Korisnik dodat u game_{gameID}!"
                );
            }

            await base.OnConnectedAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"SIGNALR ERROR: {ex}");
            Context.Abort();
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine("SIGNALR: Konekcija prekinuta!");

        if (exception != null)
        {
            Console.WriteLine($"SIGNALR DISCONNECT ERROR: {exception}");
        }

        await base.OnDisconnectedAsync(exception);
    }
    public async Task JoinGameRoom(int gameID)
    {
        var httpContext = Context.GetHttpContext();

        var token = httpContext?
            .Request.Query["access_token"].ToString();

        if (string.IsNullOrEmpty(token))
            throw new HubException("Token nije pronađen!");

        var user = await _authService.GetUserByTokenAsync(token);

        if (user == null)
            throw new HubException("Korisnik nije pronađen!");

        bool isPlayer = await _gameService.IsPlayerInGameAsync(
            gameID,
            user.ID
        );

        if (!isPlayer)
            throw new HubException("Niste član ove partije!");

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"game_{gameID}"
        );

        Console.WriteLine($"SIGNALR: Korisnik {user.ID} ušao u game_{gameID}!");
    }

    public async Task LeaveGameRoom(int gameID)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            $"game_{gameID}"
        );

        Console.WriteLine($"SIGNALR: Konekcija napustila game_{gameID}!");
    }



}
