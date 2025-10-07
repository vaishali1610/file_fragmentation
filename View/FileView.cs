using System;

namespace FileFragmentation.View
{
    public class FileView
    {
        public string GetFileName()
        {
            Console.Write("Enter the file name (with .txt extension): ");
            return Console.ReadLine();
        }

        public string GetParagraph()
        {
            Console.WriteLine("Enter the paragraph you want to save:");
            return Console.ReadLine();
        }
        public int GetCharCount(){
            Console.WriteLine("Enter the number of characters you will need in a file");
            return Console.ReadLine();
        }
    }
}
