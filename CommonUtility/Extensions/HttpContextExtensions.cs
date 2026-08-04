using System;
using System.Web;

namespace CommonUtility
{
	public static class HttpContextExtensions
	{
		public static bool UrlContains(this HttpContext context, string segment)
		{
			try
			{
				return context.Request.Url.ToString().Contains(segment);
			}
			catch (Exception)
			{
				return false;
			}
		}

		public static bool IsSameDomain(this HttpContext context, string url)
		{
			try
			{
				var currentHost = context.Request.Url.Authority;

				Uri urlResult = null;
				if (Uri.TryCreate(url, UriKind.Absolute, out urlResult))
				{
					var postBackHost = urlResult.Authority;
					return string.Equals(currentHost, postBackHost, StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}