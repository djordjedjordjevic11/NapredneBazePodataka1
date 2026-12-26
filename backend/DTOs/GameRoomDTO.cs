namespace NapredneBazePodataka1.DTOs;

public class GameRoomDTO
{
    public int GameID{get; set;}
    public string Name{get; set;}=string.Empty;
    public string Status{get; set;}=string.Empty;
    public int PlayersCount{get; set;}
    public List<GameRoomPlayerDTO>Players{get; set;}=new();
    public string? Letter { get; set; }
   public string? StartedByUserName { get; set; }
}