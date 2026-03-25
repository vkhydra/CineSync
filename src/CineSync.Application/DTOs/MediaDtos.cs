namespace CineSync.Application.DTOs.Media;

public record CreateMediaDto(int Type, string Title, string? Description = null, int? Year = null);

public record UpdateMediaDto(string Title, string? Description = null, int? Year = null);

public record MediaResponseDto(Guid Id, int Type, string Title, string? Description, int? Year, DateTime DateCreated);

public record GetMediasQueryDto(int? Type = null, int PageNumber = 1, int PageSize = 20);
