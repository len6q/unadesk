using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace PdfProcessor.Worker.Pdf;

public class PdfTextExtractor : IPdfTextExtractor
{
    public string Extract(string filePath)
    {
        using var document = PdfDocument.Open(filePath);
        var builder = new StringBuilder();

        foreach (var page in document.GetPages())
            builder.AppendLine(ExtractPageText(page));

        return builder.ToString().Trim();
    }

    private static string ExtractPageText(Page page) =>
        string.Join(" ", page.GetWords().Select(w => w.Text));
}
