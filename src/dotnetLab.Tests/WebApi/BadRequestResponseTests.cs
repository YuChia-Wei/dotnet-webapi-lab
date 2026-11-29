using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dotnetLab.WebApi.ApiInfra.ParameterValidators;
using dotnetLab.WebApi.Controllers.Validators;
using dotnetLab.WebApi.ApiInfra.ResponseWrapper;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace dotnetLab.Tests.WebApi;

/// <summary>驗證 MVC 錯誤回應包裝時保留的內容。</summary>
public sealed class BadRequestResponseTests
{
    /// <summary>保留來自驗證器的文字。</summary>
    [Fact]
    public async Task Missing_parameter_returns_original_message_without_running_actionAsync()
    {
        var action = new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor());
        var context = new ActionExecutingContext(action, [], new Dictionary<string, object?>(), new object());
        var validator = new ParameterValidatorAttribute(typeof(SimpleDocQueryValidator));
        await validator.OnActionExecutionAsync(context, () => throw new InvalidOperationException("Unexpected action execution"));

        var result = Assert.IsType<BadRequestObjectResult>(context.Result);
        var error = Wrap(result.Value!);
        Assert.Equal("err-bad-request", error.ErrorCode);
        Assert.Equal("未輸入 Parameter", error.Message);
        Assert.Null(error.Description);
    }

    /// <summary>即使沒有 Title 也能取得欄位訊息與穩定的錯誤代碼。</summary>
    [Fact]
    public void Validation_without_title_retains_field_error()
    {
        var problem = new ValidationProblemDetails(new Dictionary<string, string[]> { ["id"] = ["請填寫序號"] }) { Title = null };
        var error = Wrap(problem);
        Assert.Equal("err-bad-request", error.ErrorCode);
        Assert.Equal("請填寫序號", error.Message);
    }

    /// <summary>沒有驗證錯誤內容時保留原始 400 回應。</summary>
    [Fact]
    public void Missing_error_information_preserves_the_result()
    {
        var empty = new BadRequestObjectResult(new List<ValidationFailure>());
        Assert.Same(empty, ApplyFilter(empty));

        var missing = new BadRequestObjectResult((object?)null);
        Assert.Same(missing, ApplyFilter(missing));
    }

    /// <summary>來源明確給定的空字串與空白訊息會原樣輸出。</summary>
    [Fact]
    public void Explicit_error_values_are_preserved()
    {
        var original = new ApiErrorInformation { ErrorCode = "", Message = " " };
        Assert.Same(original, Wrap(original));

        var failures = new List<ValidationFailure> { new("field", " ") { ErrorCode = "" } };
        var error = Wrap(failures);
        Assert.Equal("", error.ErrorCode);
        Assert.Equal(" ", error.Message);
    }

    /// <summary>自訂格式的 400 仍交給 MVC 依原始結果輸出。</summary>
    [Fact]
    public void Custom_payload_preserves_the_result()
    {
        var original = new BadRequestObjectResult(new { reason = "validation", field = "description" });
        Assert.Same(original, ApplyFilter(original));
    }

    private static ApiErrorInformation Wrap(object value)
    {
        var result = Assert.IsType<BadRequestObjectResult>(ApplyFilter(new BadRequestObjectResult(value)));
        var envelope = Assert.IsType<ApiResponse<ApiErrorInformation>>(result.Value);
        return Assert.IsType<ApiErrorInformation>(envelope.Data);
    }

    private static IActionResult ApplyFilter(BadRequestObjectResult result)
    {
        using var services = new ServiceCollection().BuildServiceProvider();
        var http = new DefaultHttpContext { RequestServices = services };
        var action = new ActionContext(http, new RouteData(), new ActionDescriptor());
        var context = new ResultExecutingContext(action, [], result, new object());
        new ApiResponseWrappingFilter().OnResultExecuting(context);
        return context.Result;
    }
}