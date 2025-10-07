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
        public void SplitFiles(int count)
        {
            try
            {
                string content;
                using (StreamReader reader = new StreamReader(FileName))
                {
                    content = reader.ReadToEnd();
                }

                int splitted = (int)Math.Ceiling((double)content.Length / count);
                int paddingLength = splitted.ToString().Length; 

                for (int i = 0; i < splitted; i++)
                {
                    int startIndex = i * count;
                    int remaining = content.Length - startIndex
                    int length = Math.Min(count, remaining ); //to handle the last chunk of the file minimum
                    string chunk = content.Substring(startIndex, length);
                    string fragmentFileName = (i + 1).ToString().PadLeft(paddingLength, '0') + ".txt";
                    File.WriteAllText(fragmentFileName, chunk);
                    Console.WriteLine($"Created fragment: {fragmentFileName}");
                }

                Console.WriteLine("Fragmentation completed!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during file fragmentation: {ex.Message}");
            }
        }
    }
}
