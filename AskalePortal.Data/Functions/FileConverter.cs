using AskalePortal.Data.ResponseModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskalePortal.Data.Functions
{
    public class FileConverter
    {

        static public ResponseByteArray convertByte(string destination, string file, string fileName)
        {
            if (string.IsNullOrWhiteSpace(destination) || string.IsNullOrWhiteSpace(file))
            {
                throw new ArgumentException("Dosya yolu boş olamaz.");
            }

            string rootPath = Path.GetFullPath(destination);
            string candidatePath = Path.GetFullPath(Path.Combine(rootPath, file));
            string rootWithSeparator = rootPath.EndsWith(Path.DirectorySeparatorChar)
                ? rootPath
                : rootPath + Path.DirectorySeparatorChar;
            StringComparison comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            if (!candidatePath.StartsWith(rootWithSeparator, comparison))
            {
                throw new UnauthorizedAccessException("İzin verilen klasörün dışındaki dosyalara erişilemez.");
            }

            return new ResponseByteArray
            {
                file = File.ReadAllBytes(candidatePath),
                name = Path.GetFileName(candidatePath),
                fileName = fileName
            };
        }

    }

}
