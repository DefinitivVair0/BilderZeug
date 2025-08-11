using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using static BilderZeug.Structs;

namespace BinderZeug
{
    internal class Program
    {
        static void Main()
        {

            string? dir = Log("Path: ", true, true);
            if (dir is null) throw new ArgumentNullException(nameof(dir));

            if (!Directory.Exists(dir))
            {
                Log("Direcotry does not exist.");
                return;
            }

            string[] dirs = Directory.GetDirectories(dir);
            List<EzBitmap> files = [];

            Log("Preparing Files...", true);

            RemoveColisions(dir);

            int sqnr = 0;

            foreach (var item in Directory.GetFiles(dir))
            {
                Log(item);
                sqnr++;

                files.Add(new EzBitmap(item, sqnr));
            }

            if (dirs.Length > 0)
            {
                foreach (var d in dirs)
                {
                    RemoveColisions(d);

                    foreach (var item in Directory.GetFiles(d))
                    {
                        Log(item);
                        sqnr++;

                        files.Add(new EzBitmap(item, sqnr));
                    }
                }
            }

            Log("Deleting Data...", true);

            Parallel.ForEach<EzBitmap>(files, currentElement => { Log(currentElement.DeleteData()); });

            string dirParent = Directory.GetParent(dir)!.FullName;

            string newDirPath = string.Empty;
            do
            {
                newDirPath = Path.Combine(dirParent, (Log("Directory Name: ", true, true) ?? "newDir"));
            } while (Directory.Exists(newDirPath));

            Directory.CreateDirectory(newDirPath);


            if (!CreateZip(dir, Path.Combine(newDirPath, "Fotos.zip")))
            {
                Log("Zip creation process canceled.", true, true);
                return;
            }

            string result = Log("Delete folder y/N? ", true, true) ?? "n";
            if (result.ToLower().Equals("y"))
            {
                Log("Deleting folder...", true);
                try
                {
                    Directory.Delete(dir, true);
                }
                catch (Exception e)
                {
                    Log($"Error deleting folder {dir}: {e.Message}");
                }
            }

            Log(dir + " -> Deleted");


            Log("Hashing SHA256...", true);

            string hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(newDirPath, "Fotos.zip"))));

            Log(hash);

            File.Create(Path.Combine(newDirPath, "SHA256.txt")).Close();
            using (StreamWriter sw = new(Path.Combine(newDirPath, "SHA256.txt")))
            {
                sw.WriteLine(hash);
                sw.Close();
            }

            Log("\n---DONE---", true, true);
            return;
        }


        private static bool CreateZip(string path, string zipPath)
        {
            Log("Zipping...", true);

            try
            {
                if (File.Exists(zipPath))
                {
                    File.Delete(zipPath);
                    Log($"Deleted existing zip file: {zipPath}");
                }

                Log(path + " -> " + zipPath);
                ZipFile.CreateFromDirectory(path, zipPath, CompressionLevel.Optimal, false);
            }
            catch (Exception e)
            {
                Log($"Error creating zip file: {e.Message}");
                return false;
            }

            Log($"Created zip file: {zipPath}");
            return true;
        }

        private static void RemoveColisions(string path)
        {
            System.Text.RegularExpressions.Regex regEx = new(@"IMAGE_\d*\.png");
            string[] qry = [.. Directory.GetFiles(path).Where(f => regEx.IsMatch(f))];

            Parallel.ForEach<string>(qry, item =>
            {
                string newpath = item[..^4] + "_TEMP.png";
                Console.WriteLine(item + " -> " + newpath);
                try
                {
                    File.Move(item, newpath);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error moving file {item}: {e.Message}");
                }
            });
        }

        public static string? Log(string message, bool header = false, bool awaitInput = false)
        {
            if (header)
            {
                Console.ForegroundColor = ConsoleColor.White;
                if (awaitInput)
                {
                    Console.Write("\n" + message);
                    return Console.ReadLine() ?? null;
                }
                else
                {
                    Console.WriteLine(message);
                }
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }
            else
            {
                Console.WriteLine(message);
            }

            return string.Empty;
        }
    }
}
