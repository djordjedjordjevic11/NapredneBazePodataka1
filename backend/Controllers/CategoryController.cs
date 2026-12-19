using Microsoft.AspNetCore.Mvc;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Services;

namespace NapredneBazePodataka1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController:ControllerBase
{
    private readonly CategoryService _categoryService;
    public CategoryController(CategoryService categoryService)
    {
        _categoryService=categoryService;
    }
    [HttpPost("AddWord")]
    public async Task<IActionResult>AddWord([FromBody]CategoryWordDTO cw)
    {
        await _categoryService.AddWordAsync(cw.Category, cw.Word);
        return Ok($"Rec {cw.Word} je uspesno dodata!");
    }
    [HttpPost("AddWords")]
    public async Task<IActionResult> AddWords([FromBody] CategoryWordsDTO cw)
    {
        await _categoryService.AddWordsAsync(cw.Category, cw.Words);
        return Ok("Dodate su sve reci iz liste!");
    }
    [HttpGet("GetAllWords/{category}")]
    public async Task<IActionResult> GetAllWords(string category)
    {
        var words=await _categoryService.GetAllWordsAsync(category);
        return Ok(words);
    }
    [HttpGet("GetWordCount/{category}")]
    public async Task<ActionResult>GetWordCount(string category)
    {
        var count=_categoryService.GetWordCountAsync(category);
        return Ok(count);
    }
    [HttpGet("WordCheck/{category}/{word}")]
    public async Task<IActionResult>GetWordCheck(string category, string word)
    {
        var isValid=await _categoryService.IsValidWordAsync(category, word);
        return Ok(isValid);
    }
    [HttpDelete("DeleteWord")]
    public async Task<IActionResult>DeleteWord(string category, string word)
    {
        var deleted=await _categoryService.DeleteWordAsync(category, word);
        if(!deleted)
        {
            return NotFound("Rec nije nadjena!");
        }
        return Ok("Rec uspesno obrisana!");
    }
}