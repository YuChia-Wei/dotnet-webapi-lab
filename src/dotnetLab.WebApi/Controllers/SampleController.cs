using dotnetLab.Application.SimpleDocument.Commands;
using dotnetLab.Application.SimpleDocument.Queries;
using dotnetLab.WebApi.ApiInfra.ParameterValidators;
using dotnetLab.WebApi.ApiInfra.ResponseWrapper;
using dotnetLab.WebApi.Controllers.Requests;
using dotnetLab.WebApi.Controllers.Validators;
using dotnetLab.WebApi.Controllers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace dotnetLab.WebApi.Controllers;

/// <summary>
/// Sample Api (use CQRS Pattern)
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/Sample")]
public class SampleController : ControllerBase
{
    private readonly IGetSimpleDocumentUseCase _getDocument;
    private readonly ICreateSimpleDocumentUseCase _createDocument;
    private readonly IUpdateSimpleDocumentDescriptionUseCase _updateDescription;

    /// <summary>初始化範例文件控制器。</summary>
    public SampleController(
        IGetSimpleDocumentUseCase getDocument,
        ICreateSimpleDocumentUseCase createDocument,
        IUpdateSimpleDocumentDescriptionUseCase updateDescription)
    {
        this._getDocument = getDocument;
        this._createDocument = createDocument;
        this._updateDescription = updateDescription;
    }

    /// <summary>
    /// get simple doc
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpGet]
    [HttpGet("use-fluent-validation")]
    [ParameterValidator<SimpleDocQueryValidator>]
    // [ApiPermissionAuthorize(Policy = "SamplePolicy",
    //                         Roles = "Admin",
    //                         AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
    //                         PermissionRule = "sampleAPIPermissionRule")]
    // [ApiPermissionAuthorize("SamplePolicy", "sampleAPIPermissionRule")]
    // [ApiPermissionAuthorize("sampleAPIPermissionRule")]
    [ProducesResponseType<ApiResponse<SimpleDocumentViewModel>>(200)]
    public async Task<IActionResult> Get([FromQuery] SimpleDocQueryRequest request)
    {
        var simpleDocumentDto = await this._getDocument.ExecuteAsync(request.SerialId, this.HttpContext.RequestAborted);
        var simpleDocumentViewModel = new SimpleDocumentViewModel
        {
            SerialId = simpleDocumentDto.SerialId,
            Description = simpleDocumentDto.Description,
            DocumentNum = simpleDocumentDto.DocumentNum
        };
        return this.Ok(simpleDocumentViewModel);
    }

    /// <summary>
    /// test api response warpper
    /// </summary>
    /// <returns></returns>
    [HttpGet("use-data-annotations-validation")]
    [ProducesResponseType<ApiResponse<SimpleDocumentViewModel>>(200)]
    public async Task<IActionResult> Get([FromQuery] DataAnnotationsValidateRequest request)
    {
        return this.Ok("");
    }

    /// <summary>
    /// test api response warpper
    /// </summary>
    /// <returns></returns>
    [HttpGet("action-result")]
    public async Task<IActionResult> GetActionResult()
    {
        return this.Ok("");
    }

    /// <summary>
    /// get error response by dotnet exception
    /// </summary>
    /// <returns></returns>
    [HttpGet("exception/dotnet-exception")]
    [ProducesResponseType<ApiResponse<ApiErrorInformation>>(200)]
    public async Task<IActionResult> GetDotnetExceptionResponse()
    {
        throw new ArgumentOutOfRangeException();
    }

    /// <summary>
    /// get error response by custom exception
    /// </summary>
    /// <returns></returns>
    [HttpGet("exception/custom-exception")]
    [ProducesResponseType<ApiResponse<ApiErrorInformation>>(200)]
    public async Task<IActionResult> GetExceptionResponse()
    {
        throw new ErrorCodeException("err-my-error");
    }

    /// <summary>
    /// test api response warpper
    /// </summary>
    /// <returns></returns>
    [HttpGet("object")]
    public async Task<object> GetObject()
    {
        return "Hello World";
    }

    /// <summary>
    /// create simple doc
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    [ParameterValidator<NewSimpleDocumentRequestValidator>]
    [ProducesResponseType<ApiResponse<int>>(200)]
    public async Task<IActionResult> Post([FromBody] NewSimpleDocumentRequest request)
    {
        var input = new CreateSimpleDocumentInput(request.DocumentNum, request.Description);
        var serialId = await this._createDocument.ExecuteAsync(input, this.HttpContext.RequestAborted);
        return this.Ok(serialId);
    }

    /// <summary>
    /// update simple doc Description
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPatch]
    [ParameterValidator<UpdateSimpleDocumentDescriptionRequestValidator>]
    [ProducesResponseType<ApiResponse<bool>>(200)]
    public async Task<IActionResult> Post([FromBody] UpdateSimpleDocumentDescriptionRequest request)
    {
        var input = new UpdateSimpleDocumentDescriptionInput(request.SerialId, request.Description);
        await this._updateDescription.ExecuteAsync(input, this.HttpContext.RequestAborted);
        // v1 的 PATCH 回應沿用整數 0，更新結果由應用層以 bool 表示。
        return this.Ok(0);
    }
}