namespace NapredneBazePodataka1.Models;

public class Game
{
    public int ID{get; set;}
    public int CreatorID{get; set;}
    public string Name{get; set;}=string.Empty;
    public string Status{get; set;}="Waiting";
    public DateTime CreatedAt{get; set;}
    public int StartedBy{get; set;}
}