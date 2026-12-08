using ClosedXML.Excel;

namespace ScraperDemo.Tests;

public sealed class ExcelExporterTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xlsx");

    private static readonly Book[] Books =
    [
        new("First Book", 51.77m, 3, "In stock", 22, "https://books.toscrape.com/catalogue/first_1/index.html"),
        new("Second Book", 10.23m, 5, "In stock", null, "https://books.toscrape.com/catalogue/second_2/index.html"),
    ];

    public void Dispose() => File.Delete(_path);

    [Fact]
    public void EnglishModeLeavesNoChineseText()
    {
        ExcelExporter.Export(Books, _path, includeStockCount: true, new DateTime(2026, 12, 8), Lang.En);

        using var wb = new XLWorkbook(_path);
        Assert.Equal(["Books", "Summary"], wb.Worksheets.Select(w => w.Name));
        Assert.Equal(
            ["#", "Title", "Price (£)", "Rating", "Stars", "Availability", "Stock Qty", "URL"],
            wb.Worksheet("Books").Row(1).CellsUsed().Select(c => c.GetString()));
        Assert.All(wb.Worksheets, ws =>
            Assert.All(ws.CellsUsed(), c => Assert.DoesNotMatch(@"\p{IsCJKUnifiedIdeographs}", c.GetFormattedString())));
    }

    [Fact]
    public void HeaderTextIsWhiteInEveryColumn()
    {
        ExcelExporter.Export(Books, _path, includeStockCount: true, new DateTime(2026, 12, 8));

        using var wb = new XLWorkbook(_path);
        Assert.All(wb.Worksheet("書籍清單").Row(1).CellsUsed(),
            c => Assert.Equal(XLColor.White, c.Style.Font.FontColor));
    }
}
