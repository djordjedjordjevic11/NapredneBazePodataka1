namespace NapredneBazePodataka1.Services;

using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;

public class AuthService
{
    private static readonly TimeSpan SessionTtl=TimeSpan.FromHours(1);
    private readonly UserRepository _userRepository;
    private readonly PasswordHasher<User> _passwordHasher = new();
    private readonly SessionRepository _sessionRepository;
    public AuthService(UserRepository userRepository, SessionRepository sessionRepository)
    {
        _userRepository = userRepository;
        _sessionRepository=sessionRepository;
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

    public async Task<string?> LoginAsync(UserLoginDTO d)
    {
        var user=await _userRepository.GetByUserNameAsync(d.UserName.Trim());
        if(user==null)
         return null;

        var result=_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, d.Password);
        if(result==PasswordVerificationResult.Failed)
        return null;

        var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        await _sessionRepository.CreateAsync(token, user.ID, SessionTtl);

        return token;
    }

    public async Task<User?> GetUserByTokenAsync(string token)
    {
        var userId=await _sessionRepository.GetUserByIdAsync(token);

        if(userId==null) return null;

        await _sessionRepository.ExtendAsync(token, SessionTtl);

        return await _userRepository.GetByIdAsync(userId.Value);
    }

    public async Task LogOutAsync(string token)
    {
        await _sessionRepository.DeleteAsync(token);
    }
}