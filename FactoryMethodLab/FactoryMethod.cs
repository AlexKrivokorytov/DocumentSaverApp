using System;
using System.IO;
using System.Text;

namespace FactoryMethodLab
{
    // --- 1. Product Interface ---
    /// <summary>
    /// Abstract Product: Defines interface for saving documents.
    /// </summary>
    public abstract class DocumentSaver
    {
        protected string Text { get; }

        public DocumentSaver(string text)
        {
            Text = text;
        }

        public abstract string Save(string filename);
    }

    // --- 2. Concrete Products ---
    /// <summary>
    /// Concrete Product: Saves a valid HTML file.
    /// </summary>
    public class HtmlSaver : DocumentSaver
    {
        public HtmlSaver(string text) : base(text) { }

        public override string Save(string filename)
        {
            var paragraphs = Text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            var pTags = new StringBuilder();
            foreach (var p in paragraphs)
            {
                pTags.AppendLine("      <p>");
                pTags.AppendLine($"         {p.Trim()}");
                pTags.AppendLine("      </p>");
            }

            string htmlContent = $@"<!DOCTYPE html>
<html lang=""en"">
   <head>
      <meta charset=""UTF-8"">
      <title>HTML Document</title>
   </head>
   <body>
{pTags.ToString().TrimEnd()}
   </body>
</html>";

            File.WriteAllText(filename, htmlContent, Encoding.UTF8);
            return htmlContent;
        }
    }

    /// <summary>
    /// Concrete Product: Saves plain text file.
    /// </summary>
    public class TxtSaver : DocumentSaver
    {
        public TxtSaver(string text) : base(text) { }

        public override string Save(string filename)
        {
            File.WriteAllText(filename, Text, Encoding.UTF8);
            return Text;
        }
    }

    /// <summary>
    /// Concrete Product: Saves binary file.
    /// </summary>
    public class BinarySaver : DocumentSaver
    {
        public BinarySaver(string text) : base(text) { }

        public override string Save(string filename)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(Text);
            File.WriteAllBytes(filename, bytes);
            return Text;
        }
    }

    // --- 3. Creator Interface ---
    /// <summary>
    /// Abstract Creator: Declares factory method.
    /// </summary>
    public abstract class DocumentCreator
    {
        protected string Text { get; }

        public DocumentCreator(string text)
        {
            Text = text;
        }

        public abstract DocumentSaver CreateSaver();

        public string SaveDocument(string filename)
        {
            var saver = CreateSaver();
            string content = saver.Save(filename);
            Console.WriteLine($@"Saved file ""{filename}"" using {saver.GetType().Name}");
            return content;
        }
    }

    // --- 4. Concrete Creators ---
    public class HtmlDocumentCreator : DocumentCreator
    {
        public HtmlDocumentCreator(string text) : base(text) { }

        public override DocumentSaver CreateSaver()
        {
            return new HtmlSaver(Text);
        }
    }

    public class TextDocumentCreator : DocumentCreator
    {
        public TextDocumentCreator(string text) : base(text) { }

        public override DocumentSaver CreateSaver()
        {
            return new TxtSaver(Text);
        }
    }

    public class BinaryDocumentCreator : DocumentCreator
    {
        public BinaryDocumentCreator(string text) : base(text) { }

        public override DocumentSaver CreateSaver()
        {
            return new BinarySaver(Text);
        }
    }
}
