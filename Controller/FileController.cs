using FileFragmentation.Model;
using FileFragmentation.View;

namespace FileFragmentation.Controller
{
    public class FileController
    {
        private FileHandler fileHandler;
        private FileView fileView;

        public FileController()
        {
            fileView = new FileView();
        }

        public void Start()
        {
            string fileName = fileView.GetFileName();
            fileHandler = new FileHandler(fileName);

            string paragraph = fileView.GetParagraph();
            fileHandler.AppendParagraph(paragraph);

            string charCount = fileView.GetCharCount();
            fileHandler.SplitFiles(int.Parse(charCount));
            string outputFilename = fileView.GetOutputFileName();
            fileHandler.DefragmentFiles(outputFilename);
        }
    }
}
