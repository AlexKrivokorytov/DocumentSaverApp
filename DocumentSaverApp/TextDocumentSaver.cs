public class TextDocumentSaver : DocumentSaverBase
{
    public TextDocumentSaver(string content) : base(content) { }

    protected override IDocumentSaver CreateSaver()
    {
        return new TextSaver(content);
    }
}
