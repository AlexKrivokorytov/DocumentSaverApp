using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Linq;
using FactoryMethodLab;
using HtmlAgilityPack;

namespace FactoryMethodLab.Tests
{
    [TestClass]
    public class HtmlSaverTests
    {
        private const string TestFilename = "test_document.html";

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(TestFilename))
                File.Delete(TestFilename);
        }

        [TestMethod]
        public void Test_SingleParagraph_Is_Valid_And_Correct()
        {
            // Arrange
            string textContent = "This is a single paragraph.";
            var saver = new HtmlSaver(textContent);
            int expectedParagraphs = 1;

            // Act
            saver.Save(TestFilename);

            // Assert
            string htmlContent = File.ReadAllText(TestFilename);
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlContent);

            Assert.IsFalse(doc.ParseErrors.Any(), "Generated HTML has parsing errors (invalid).");

            var paragraphs = doc.DocumentNode.SelectNodes("//body/p");

            Assert.IsNotNull(paragraphs, "No <p> tags found in <body>.");
            Assert.AreEqual(expectedParagraphs, paragraphs.Count, $"Expected {expectedParagraphs} paragraph(s), found {paragraphs.Count}.");
            Assert.AreEqual(textContent, paragraphs[0].InnerText.Trim(), "Paragraph content does not match.");
        }

        [TestMethod]
        public void Test_MultipleParagraphs_Are_Correctly_Separated()
        {
            // Arrange
            string textContent = "First paragraph.\n\nSecond paragraph.\nThird paragraph.";
            var saver = new HtmlSaver(textContent);
            int expectedParagraphs = 3;

            // Act
            saver.Save(TestFilename);

            // Assert
            string htmlContent = File.ReadAllText(TestFilename);
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlContent);

            Assert.IsFalse(doc.ParseErrors.Any(), "Generated HTML has parsing errors (invalid).");

            var paragraphs = doc.DocumentNode.SelectNodes("//body/p");

            Assert.IsNotNull(paragraphs, "No <p> tags found in <body>.");
            Assert.AreEqual(expectedParagraphs, paragraphs.Count, $"Expected {expectedParagraphs} paragraph(s), found {paragraphs.Count}.");

            Assert.AreEqual("First paragraph.", paragraphs[0].InnerText.Trim());
            Assert.AreEqual("Second paragraph.", paragraphs[1].InnerText.Trim());
            Assert.AreEqual("Third paragraph.", paragraphs[2].InnerText.Trim());
        }

        [TestMethod]
        public void Test_EmptyDocument_Is_Valid_And_Has_No_Paragraphs()
        {
            // Arrange
            string textContent = "";
            var saver = new HtmlSaver(textContent);
            int expectedParagraphs = 0;

            // Act
            saver.Save(TestFilename);

            // Assert
            string htmlContent = File.ReadAllText(TestFilename);
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlContent);

            Assert.IsFalse(doc.ParseErrors.Any(), "Generated HTML has parsing errors (invalid).");

            var paragraphs = doc.DocumentNode.SelectNodes("//body/p");

            if (paragraphs != null)
                Assert.AreEqual(expectedParagraphs, paragraphs.Count, $"Expected {expectedParagraphs} paragraphs, found {paragraphs.Count}.");
            else
                Assert.AreEqual(expectedParagraphs, 0, "Empty document should contain no <p> tags.");
        }
    }
}
