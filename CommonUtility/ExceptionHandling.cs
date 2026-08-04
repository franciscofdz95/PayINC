using System;

namespace CommonUtility
{
    public class ExceptionHandling
    {
        public static string GetInnerException(string exceptionString, Exception ex)
        {
            try
            {
                if (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message))
                    return $"Message: {ex.InnerException.Message}\n {GetInnerException(exceptionString, ex.InnerException)}";
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
