namespace NapredneBazePodataka1.DTOs;

public class GameRoomPlayerDTO
{
    public int UserID{get; set;}
    public string UserName{get; set;}=string.Empty;
    public string Name{get; set;}=string.Empty;
    public string LastName{get; set;}=string.Empty;
    public int Points{get; set;}
    public bool IsCreator{get; set;}
}