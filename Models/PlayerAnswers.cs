namespace NapredneBazePodataka1.Models;

public class PlayerAnswers
{
    public int GameID{get; set;}
    public int UserID{get; set;}
    public int RoundID{get; set;}
  
    public string Country{get; set;}=string.Empty;
    public string City{get; set;}=string.Empty;
    public string Animal{get; set;}=string.Empty;
    public string River{get; set;}=string.Empty;
    public string Mountain{get; set;}=string.Empty;   
}