using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;

namespace BilderZeug
{
    public class Structs
    {
        public class EzBitmap
        {
            private Bitmap Bitmap{ get; init; }

            private string FullPath => Path.Combine(_rootPath, _fileName);

            private int _sequenceNumber;
            private string _rootPath;
            private string _fileName;

            public EzBitmap(string FilePath, int sqnr)
            {
                Bitmap = new Bitmap(FilePath);
                _rootPath = FilePath[..(FilePath.LastIndexOf('\\') + 1)];
                _fileName = Path.GetFileName(FilePath);
                _sequenceNumber = sqnr;
            }

            public string DeleteData()
            {
                StringBuilder log = new();
                log.Append(FullPath);
                string newpath = Path.Combine(_rootPath, $"IMAGE_{_sequenceNumber}.png");

                try
                {
                    Bitmap.Save(newpath, ImageFormat.Png);
                }
                catch (Exception e)
                {
                    log.Append($" -> Failed\n");
                    log.Append($"Error saving file {FullPath}: {e.Message}\n\n");
                    Bitmap.Dispose();
                    return log.ToString();
                }

                log.Append($" -> Saved");
                Bitmap.Dispose();
                try
                {
                    File.Delete(FullPath);
                }
                catch (Exception e)
                {
                    log.Append($" -> Failed\n");
                    log.Append($"Error deleting file {FullPath}: {e.Message}\n\n");
                    Bitmap.Dispose();
                    return log.ToString();
                }
                log.Append($" -> Deleted");
                return log.ToString();
            }
        }
    }
}
