using System.IO;

public class TextSaver : IDocumentSaver
{
    private readonly string content;

    public TextSaver(string content)
    {
        this.content = content;
    }

    public void Save(string filePath)
    {
        File.WriteAllText(filePath, content ?? string.Empty);
    }
}
