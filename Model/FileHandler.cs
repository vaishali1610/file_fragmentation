using System;
using System.IO;

namespace FileFragmentation.Model
{
    public class FileHandler
    {
        public string FileName { get; private set; }

        public FileHandler(string fileName)
        {
            FileName = fileName;
        }

        public void AppendParagraph(string paragraph)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FileName, true)) // append mode
                {
                    writer.Write(paragraph);
                }
                Console.WriteLine($"Paragraph successfully written to {FileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }
        
    }
}
