using System;
using System.IO;

namespace CommonUtility
{
    public static class DirectoryExtensions
    {
        public static bool TryCreateDirectory(this string directory, Action<string> callBack)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(directory))
                {
                    throw new ArgumentNullException(nameof(directory));
                }

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                return true;
            }
            catch
            {
                callBack(directory);
            }
            return false;
        }
    }
}
