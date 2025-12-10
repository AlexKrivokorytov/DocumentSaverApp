using System.IO;

using System.Text;

public class BinarySaver : IDocumentSaver
{
    private readonly string content;

    public BinarySaver(string content)
    {
        this.content = content;
    }

    public void Save(string filePath)
    {
        var bytes = Encoding.UTF8.GetBytes(content ?? string.Empty);
        File.WriteAllBytes(filePath, bytes);
    }
}
