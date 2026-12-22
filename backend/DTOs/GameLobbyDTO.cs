namespace NapredneBazePodataka1.DTOs;

public class GameLobbyDTO
{
    public int ID{get; set;}
    public string Name{get; set;}=string.Empty;
    public int CreatorID{get; set;}
    public string Status{get; set;}=string.Empty;
    public long PlayersCount{get; set;}
}