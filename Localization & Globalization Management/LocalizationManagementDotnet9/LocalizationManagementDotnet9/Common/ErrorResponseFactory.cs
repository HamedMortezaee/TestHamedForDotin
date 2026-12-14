using LocalizationManagementDotnet9.Dtos;
using Microsoft.Extensions.Localization;

namespace LocalizationManagementDotnet9.Common;

public static class ErrorResponseFactory
{
    public static ErrorResponse Create(
        string errorCode,
        IStringLocalizer<SharedResource> localizer)
    {
        return new ErrorResponse(
            errorCode,
            localizer[errorCode].Value);
    }
}