using System;

namespace FileFragmentation.View
{
    public class FileView
    {
        public string GetFileName()
        {
            Console.Write("Enter the file name (like input.txt): ");
            return Console.ReadLine();
        }

        public string GetParagraph()
        {
            Console.WriteLine("Enter the paragraph you want to save:");
            return Console.ReadLine();
        }
        public string GetCharCount(){
            Console.WriteLine("Enter the number of characters you will need in a file");
            return Console.ReadLine();
        }
        public string GetOutputFileName()
        {
            Console.WriteLine("Enter output file name");
            return Console.ReadLine();
        }
    }
}
