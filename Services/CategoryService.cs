using NapredneBazePodataka1.Repo;

namespace NapredneBazePodataka1.Services;

public class CategoryService
{
    private readonly CategoryRepository _categoryRepository;

    private readonly List<string> _categories=new()
    {
        "drzava",
        "grad",
        "reka",
        "zivotinja",
        "planina"
    };
    public CategoryService(CategoryRepository categoryRepository)
    {
        _categoryRepository=categoryRepository;
    }
    public async Task AddWordAsync(string category, string word)
    {
        category=category.ToLower().Trim();
        word=word.ToLower().Trim();
        if(!_categories.Contains(category))
        {
            throw new ArgumentException("Nepostojeca kategorija!");
        }
        if(string.IsNullOrWhiteSpace(word))
        {
            throw new ArgumentException("Rec ne sme biti prazna!");
        }
        await _categoryRepository.AddWordAsync(category, word);
    }
    public async Task AddWordsAsync(string category, List<string>words)
    {
        category=category.ToLower().Trim();
        if(!_categories.Contains(category))
        {
            throw new ArgumentException("Nepostojeca kategorija!");
        }
        words=words.Where(word=>!string.IsNullOrWhiteSpace(word)).Select(word=>word.ToLower().Trim()).ToList();
        await _categoryRepository.AddWordsAsync(category, words);        
    }
    public async Task<bool> IsValidWordAsync(string category, string word)
    {
        category=category.ToLower().Trim();
        word=word.ToLower().Trim();

        if(!_categories.Contains(category))
        {
            throw new ArgumentException("Nepostojeca kategorija!");
        }
        if(string.IsNullOrWhiteSpace(word))
        {
            return false;
        }
        return await _categoryRepository.IsValidWordAsync(category, word);
    }
    public async Task<List<string>> GetAllWordsAsync(string category)
    {
        category=category.ToLower().Trim();
        if(!_categories.Contains(category))
        {
            throw new ArgumentException("Nepostojeca kategorija!");
        }
        return await _categoryRepository.GetAllWordsAsync(category);
    }
    public async Task<long>GetWordCountAsync(string category)
    {
        category=category.ToLower().Trim();
        if(!_categories.Contains(category))
        {
            throw new ArgumentException("Nepostojeca kategorija!");
        }
        return await _categoryRepository.GetWordCountAsync(category);
    }

    public async Task<bool> DeleteWordAsync(string category, string word)
    {
        category=category.ToLower().Trim();
        word=word.ToLower().Trim();
        if(!_categories.Contains(category))
        {
            throw new ArgumentException("Nepostojeca kategorija!");
        }
        return await _categoryRepository.DeleteWordAsync(category, word);
    }
}