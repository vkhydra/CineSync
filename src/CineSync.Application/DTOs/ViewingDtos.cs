namespace CineSync.Application.DTOs.Viewing;

public record CreateViewingRecordDto(Guid MediaId);

public record UpdateViewingStatusDto(int Status);

public record ViewingRecordResponseDto(Guid Id, Guid MediaId, int Status, string StatusDescription, DateTime DateAdded);

public record UserViewingRecordsDto(Guid UserId, IEnumerable<ViewingRecordResponseDto> Records);
