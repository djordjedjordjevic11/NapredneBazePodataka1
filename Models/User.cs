namespace NapredneBazePodataka1.Models;

public class User
{
    public int ID{get;set;}
    public required string Name{get; set;}
    public required string LastName{get; set;}
    public required string UserName{get; set;}
    public required string PasswordHash{get; set;}
    public int TotalPoints{get; set;}
    public int GamesPlayed{get; set;}
    public DateTime CreatedAt{get; set;}=DateTime.UtcNow;
}