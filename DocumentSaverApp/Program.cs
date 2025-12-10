using System;

class Program
{
    static void Main()
    {
        string text = "Первый абзац.\r\n\r\nВторой абзац.";

        var htmlSaver = new HtmlDocumentSaver(text);
        htmlSaver.SaveDocument("doc.html");

        var txtSaver = new TextDocumentSaver(text);
        txtSaver.SaveDocument("doc.txt");

        var binSaver = new BinaryDocumentSaver(text);
        binSaver.SaveDocument("doc.bin");

        Console.WriteLine("Файлы сохранены!");
    }
}
