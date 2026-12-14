namespace LocalizationManagementDotnet9.Dtos;

public sealed record ErrorResponse(
    string Code,
    string Message);