using System;
using System.IO;
using FactoryMethodLab;

namespace FactoryMethodLab
{
    class Program
    {
        static void Main(string[] args)
        {
            string documentText = "This is the first paragraph.\n\nThis is the second paragraph with more text.\n\nThe third and final paragraph.";

            Console.WriteLine("--- Factory Method Pattern Demo ---");
            Console.WriteLine($"Input text:\n\"{documentText.Replace("\n", " ")}\"");
            Console.WriteLine("-----------------------------------");

            var htmlCreator = new HtmlDocumentCreator(documentText);
            htmlCreator.SaveDocument("document.html");

            var txtCreator = new TextDocumentCreator(documentText);
            txtCreator.SaveDocument("document.txt");

            var binCreator = new BinaryDocumentCreator(documentText);
            binCreator.SaveDocument("document.bin");

            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Demo finished. Files created in project folder.");

            //try
            //{
            //    File.Delete("document.html");
            //    File.Delete("document.txt");
            //    File.Delete("document.bin");
            //    Console.WriteLine("Temporary demo files removed.");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error while deleting files: {ex.Message}");
            //}
        }
    }
}
