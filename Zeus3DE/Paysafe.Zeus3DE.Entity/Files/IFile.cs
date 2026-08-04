using Paysafe.Zeus3DE.Util;

namespace Paysafe.Zeus3DE.Data
{
    public interface IFile
    {
        /// <summary>
        /// get: the supported mime type enum of attachment
        /// </summary>
        Constants.MimeTypes MimeType
        {
            get;
        }

        /// <summary>
        /// get: the raw bytes of the attachment
        /// </summary>
        byte[] FileBytes
        {
            get;
        }

        /// <summary>
        /// get: the file name of the attachment
        /// </summary>
        string FileName
        {
            get;
        }

        /// <summary>
        /// get: the mime type string of the attachment
        /// </summary>
        string DeclaredMimeType
        {
            get;
        }
    }
}
