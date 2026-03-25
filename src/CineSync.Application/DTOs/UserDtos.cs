namespace CineSync.Application.DTOs.User;

public record CreateUserDto(string Email, string Password, string Name);

public record LoginRequestDto(string Email, string Password);

public record LoginResponseDto(string Token, UserResponseDto User);

public record UserResponseDto(Guid Id, string Email, string Name, DateTime DateCreated);

public record UpdateUserProfileDto(string Name);
