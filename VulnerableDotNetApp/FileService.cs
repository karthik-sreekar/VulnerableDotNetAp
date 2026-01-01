using System;
using System.IO;

namespace VulnerableDotNetApp
{
    public class FileService
    {
        public static void ReadFile(string fileName)
        {
            string basePath = "C:\\Temp\\";
            string fullPath = basePath + fileName;

            string content = File.ReadAllText(fullPath);
            Console.WriteLine("File content:");
            Console.WriteLine(content);
        }
    }
}
