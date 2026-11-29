using System.Text.Json.Serialization;

namespace dotnetLab.WebApi.ApiInfra.ResponseWrapper;

/// <summary>
/// api error information
/// </summary>
public record ApiErrorInformation
{
    /// <summary>
    /// 錯誤代號
    /// </summary>
    public required string ErrorCode { get; init; }

    /// <summary>
    /// 錯誤訊息
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// 錯誤詳細說明
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }
}