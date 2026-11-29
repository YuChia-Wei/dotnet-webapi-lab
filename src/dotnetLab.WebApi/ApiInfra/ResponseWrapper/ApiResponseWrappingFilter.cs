using System.Diagnostics;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace dotnetLab.WebApi.ApiInfra.ResponseWrapper;

/// <summary>
/// 成功執行的 api 回應包裝器
/// </summary>
public class ApiResponseWrappingFilter : IResultFilter
{
    /// <summary>
    /// 在執行結果 (result) 前進行處理的方法。
    /// </summary>
    /// <param name="context">包含當前 HTTP 請求和動作的執行結果上下文。</param>
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (IsBinaryResult(context))
        {
            return;
        }

        if (TryGetSuccessResultData(context, out var successObjectResult))
        {
            // var traceId = context.HttpContext.Request.Headers["X-Trace-Id"].ToString() ?? "no-trace-id";

            var traceId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString();

            var wrappedResponse = new ApiResponse<object?>
            {
                Id = traceId,
                ApiVersion = context.HttpContext.ApiVersioningFeature.RawRequestedApiVersion,
                RequestPath = $"{context.HttpContext.Request.Path}.{context.HttpContext.Request.Method}",
                Data = successObjectResult?.Value
            };

            context.Result = new ObjectResult(wrappedResponse)
            {
                Formatters = successObjectResult?.Formatters!,
                ContentTypes = successObjectResult?.ContentTypes!,
                StatusCode = successObjectResult?.StatusCode,
                DeclaredType = successObjectResult?.DeclaredType
            };
        }

        if (context.Result is BadRequestObjectResult badRequestObjectResult
            && ExtractApiErrorInformation(badRequestObjectResult.Value) is { } apiErrorInformation)
        {
            var traceId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString();

            var wrappedResponse = new ApiResponse<ApiErrorInformation>
            {
                Id = traceId,
                ApiVersion = context.HttpContext.ApiVersioningFeature.RawRequestedApiVersion,
                RequestPath = $"{context.HttpContext.Request.Path}.{context.HttpContext.Request.Method}",
                Data = apiErrorInformation
            };

            context.Result = new BadRequestObjectResult(wrappedResponse)
            {
                Formatters = badRequestObjectResult.Formatters,
                ContentTypes = badRequestObjectResult.ContentTypes,
                StatusCode = badRequestObjectResult.StatusCode
            };
        }
    }

    /// <summary>
    /// 在執行結果 (result) 後進行處理的方法。
    /// </summary>
    /// <param name="context">包含當前 HTTP 請求和動作的執行結果上下文。</param>
    public void OnResultExecuted(ResultExecutedContext context)
    {
        // 這裡可以加入在結果執行後的處理邏輯
    }

    /// <summary>
    /// 提取關於 API 錯誤的相關資訊。
    /// </summary>
    /// <param name="value">原始 400 回應內容。</param>
    /// <returns>可辨識的錯誤資訊；其他格式保留原始回應。</returns>
    private static ApiErrorInformation? ExtractApiErrorInformation(object? value)
    {
        const string FallbackCode = "err-bad-request";

        return value switch
        {
            ApiErrorInformation error => error,
            List<ValidationFailure> failures when failures.FirstOrDefault() is { } first => new()
            {
                ErrorCode = first.ErrorCode,
                Message = first.ErrorMessage
            },
            ValidationProblemDetails validation when
                (validation.Errors.Values.SelectMany(messages => messages).FirstOrDefault()
                 ?? validation.Detail ?? validation.Title) is { } message => new()
                 {
                     ErrorCode = validation.Title ?? FallbackCode,
                     Message = message
                 },
            string text => new() { ErrorCode = FallbackCode, Message = text },
            _ => null
        };
    }

    private static bool IsBinaryResult(ResultExecutingContext context)
    {
        return context.Result is FileResult ||
               context.HttpContext.Response.ContentType?.StartsWith("image/") == true ||
               context.HttpContext.Response.ContentType == "application/octet-stream";
    }

    private static bool TryGetSuccessResultData(ResultExecutingContext context, out ObjectResult? successObjectResult)
    {
        switch (context.Result)
        {
            case OkObjectResult okResult:
                successObjectResult = okResult;
                return true;
            case ObjectResult { StatusCode: >= 200 and < 300 } objectResult:
                successObjectResult = objectResult;
                return true;
            default:
                successObjectResult = null;
                return false;
        }
    }
}