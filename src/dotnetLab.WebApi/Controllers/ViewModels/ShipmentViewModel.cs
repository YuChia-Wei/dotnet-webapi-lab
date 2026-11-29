namespace dotnetLab.WebApi.Controllers.ViewModels;

/// <summary>
/// 貨運資料
/// </summary>
public class ShipmentViewModel
{
    /// <summary>
    /// 貨運識別碼
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 追蹤號碼
    /// </summary>
    public required string TrackingNumber { get; set; }

    /// <summary>
    /// 狀態
    /// </summary>
    public required string Status { get; set; }
}