namespace NapredneBazePodataka1.Services;

using Microsoft.AspNetCore.Identity;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;

public class AuthService
{
    private readonly UserRepository _userRepository;
    private readonly PasswordHasher<User> _passwordHasher = new();
    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<User?> RegisterAsync(UserRegisterDTO r)
    {
        if (string.IsNullOrWhiteSpace(r.Name) || string.IsNullOrWhiteSpace(r.LastName) || string.IsNullOrWhiteSpace(r.UserName) || string.IsNullOrEmpty(r.Password))
        {
            throw new ArgumentException("Morate popuniti sva polja!");
        }
        var user=new User
        {
            Name=r.Name.Trim(),
            LastName=r.LastName.Trim(),
            UserName=r.UserName.Trim(),
            PasswordHash=string.Empty
        };
        user.PasswordHash=_passwordHasher.HashPassword(user, r.Password);

        return await _userRepository.CreateAsync(user);
    }
}