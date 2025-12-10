public abstract class DocumentSaverBase
{
    protected string content;

    public DocumentSaverBase(string content)
    {
        this.content = content;
    }

    protected abstract IDocumentSaver CreateSaver();

    public void SaveDocument(string filePath)
    {
        var saver = CreateSaver();
        saver.Save(filePath);
    }
}
