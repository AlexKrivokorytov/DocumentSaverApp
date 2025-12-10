using System;
using System.IO;
using System.Text;

public class HtmlSaver : IDocumentSaver
{
    private readonly string content;

    public HtmlSaver(string content)
    {
        this.content = content;
    }

    public void Save(string filePath)
    {
        var paragraphs = content.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.None);
        using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
        {
            writer.WriteLine("<!DOCTYPE html>");
            writer.WriteLine("<html lang=\"ru\">");
            writer.WriteLine("  <head>");
            writer.WriteLine("    <meta charset=\"UTF-8\">");
            writer.WriteLine("    <title>HTML Document</title>");
            writer.WriteLine("  </head>");
            writer.WriteLine("  <body>");

            foreach (var p in paragraphs)
            {
                var trimmed = p.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    writer.WriteLine("    <p>");
                    writer.WriteLine("      " + trimmed);
                    writer.WriteLine("    </p>");
                }
            }

            writer.WriteLine("  </body>");
            writer.WriteLine("</html>");
        }
    }
}
