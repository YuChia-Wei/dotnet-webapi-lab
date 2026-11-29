namespace dotnetLab.WebApi.Controllers.ViewModels;

/// <summary>
/// 商品資料
/// </summary>
public class ProductViewModel
{
    /// <summary>
    /// 識別碼
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 名稱
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// 單價
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// 重量
    /// </summary>
    public decimal Weight { get; set; }

    /// <summary>
    /// 尺寸
    /// </summary>
    public required string Dimensions { get; set; }

    /// <summary>
    /// 是否需要冷藏
    /// </summary>
    public bool RequiresRefrigeration { get; set; }
}