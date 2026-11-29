namespace dotnetLab.WebApi.ApiInfra.ResponseWrapper;

/// <summary>
/// 例外類別的擴充
/// </summary>
public static class ExceptionExtensions
{
    /// <param name="exception"></param>
    extension(Exception exception)
    {
        /// <summary>
        /// exception extension, parse to ApiErrorInformation
        /// </summary>
        /// <returns></returns>
        public ApiErrorInformation GetApiErrorInformation()
        {
            // 建立包含錯誤資訊的 api response 物件
            return new ApiErrorInformation
            {
                ErrorCode = exception.GetApiErrorCode(),
                Message = exception.Message,
                // 開發環境才將例外明細拋出去
                Description = IsDevelopment() ? exception.ToString() : exception.Message
            };
        }

        /// <summary>
        /// get api error code
        /// </summary>
        /// <returns>custom api error code, return "err-unknown" by default</returns>
        private string GetApiErrorCode()
        {
            if (exception is ErrorCodeException errorException)
            {
                return errorException.ErrorCode;
            }

            return "err-unknown";
        }
    }

    private static bool IsDevelopment()
    {
        var currentEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var isDevelopment = string.Equals(currentEnvironment, Environments.Development, StringComparison.OrdinalIgnoreCase);
        return isDevelopment;
    }
}