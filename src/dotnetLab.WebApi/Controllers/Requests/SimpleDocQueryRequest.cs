namespace dotnetLab.WebApi.Controllers.Requests;

/// <summary>依序號查詢範例文件。</summary>
public class SimpleDocQueryRequest
{
    /// <summary>
    /// 序號
    /// </summary>
    /// <example>2</example>
    public int SerialId { get; set; }
}