public class BinaryDocumentSaver : DocumentSaverBase
{
    public BinaryDocumentSaver(string content) : base(content) { }

    protected override IDocumentSaver CreateSaver()
    {
        return new BinarySaver(content);
    }
}
