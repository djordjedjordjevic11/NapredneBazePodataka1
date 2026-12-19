namespace NapredneBazePodataka1.DTOs;

public class CategoryWordsDTO
{
    public string Category{get; set;}=string.Empty;
    public List<string> Words{get; set;}=new();
}