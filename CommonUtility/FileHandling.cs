using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace CommonUtility
{
    public class FileHandling
    {

        /// <summary>
        /// destdir must end with \\
        /// </summary>
        /// <param name="DestDir"></param>
        /// <param name="F"></param>
        /// <param name="filename"></param>
        /// <param name="PrependGuid"></param>
        /// <returns></returns>
        public static FileInfo WriteToDisk(string DestDir, byte[] F, string filename, bool PrependGuid)
        {
            FileInfo fi = null;

            MemoryStream ms = new MemoryStream(F);

            string upload_root = DestDir;

            string temp_filename = filename;

            if (PrependGuid)
            {
                temp_filename = string.Format("{0}_{1}", Guid.NewGuid().ToString(), filename);
            }

            string final_path = upload_root + temp_filename;

            if (!Directory.Exists(upload_root))
            {
                Directory.CreateDirectory(upload_root);
            }

            FileStream fs = new FileStream(final_path, FileMode.Create);

            // write the memory stream containing the original
            // file as a byte array to the filestream
            ms.WriteTo(fs);

            // clean up
            ms.Close();
            fs.Close();
            fs.Dispose();

            if (File.Exists(final_path))
            {
                fi = new FileInfo(final_path);
            }

            return fi;
        }

        /// <summary>
        /// prepends a random GUID to filename
        /// </summary>
        /// <param name="DestDir"></param>
        /// <param name="F"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static FileInfo WriteToDisk(string DestDir, byte[] F, string filename)
        {
            return WriteToDisk(DestDir, F, filename, true);
        }


        public static byte[] ReadFromDisk(string absolute_filename)
        {
            string pathSource = absolute_filename;

            byte[] bytes = null;

            try
            {

                using (FileStream fsSource = new FileStream(pathSource, FileMode.Open, FileAccess.Read))
                {

                    // Read the source file into a byte array.
                    bytes = new byte[fsSource.Length];
                    int numBytesToRead = (int)fsSource.Length;
                    int numBytesRead = 0;
                    while (numBytesToRead > 0)
                    {
                        // Read may return anything from 0 to numBytesToRead.
                        int n = fsSource.Read(bytes, numBytesRead, numBytesToRead);

                        // Break when the end of the file is reached.
                        if (n == 0)
                            break;

                        numBytesRead += n;
                        numBytesToRead -= n;
                    }

                    numBytesToRead = bytes.Length;

                }
            }
            catch (FileNotFoundException ioEx)
            {
                Console.WriteLine(ioEx.Message);
            }

            return bytes;
        }



        public static void WriteToDisk(byte[] b, string absolute_filepath)
        {
            string dirname = Path.GetDirectoryName(absolute_filepath) + "\\";
            string filename = Path.GetFileName(absolute_filepath);

            WriteToDisk(dirname, b, filename, false);
        }
    }
}
