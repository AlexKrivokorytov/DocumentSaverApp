public class HtmlDocumentSaver : DocumentSaverBase
{
    public HtmlDocumentSaver(string content) : base(content) { }

    protected override IDocumentSaver CreateSaver() => new HtmlSaver(content);
}

public class TextDocumentSaver : DocumentSaverBase
{
    public TextDocumentSaver(string content) : base(content) { }

    protected override IDocumentSaver CreateSaver() => new TextSaver(content);
}

public class BinaryDocumentSaver : DocumentSaverBase
{
    public BinaryDocumentSaver(string content) : base(content) { }

    protected override IDocumentSaver CreateSaver() => new BinarySaver(content);
}
