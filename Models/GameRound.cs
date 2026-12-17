namespace NapredneBazePodataka1.Models;

public class GameRound
{
    public int RoundID{get; set;}
    public int GameID{get; set;}
    public int RoundNumber{get; set;}
    public string Letter{get; set;}=string.Empty;
    public string Status{get; set;} = "Playing";
    public DateTime StartedAt{get; set;}
    public DateTime? FinishedAt{get; set;}
}