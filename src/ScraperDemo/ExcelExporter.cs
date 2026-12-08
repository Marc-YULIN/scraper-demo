using ClosedXML.Excel;

namespace ScraperDemo;

/// <summary>把擷取結果輸出成格式化的 Excel。</summary>
public static class ExcelExporter
{
    public static void Export(IReadOnlyList<Book> books, string path, bool includeStockCount, DateTime crawledAt, Lang? lang = null)
    {
        lang ??= Lang.Zh;
        using var workbook = new XLWorkbook();
        WriteBooksSheet(workbook.AddWorksheet(lang.T("書籍清單", "Books")), books, includeStockCount, lang);
        WriteSummarySheet(workbook.AddWorksheet(lang.T("摘要", "Summary")), books, crawledAt, lang);
        workbook.SaveAs(path);
    }

    private static void WriteBooksSheet(IXLWorksheet ws, IReadOnlyList<Book> books, bool includeStockCount, Lang lang)
    {
        var headers = new List<string>
        {
            "#", lang.T("書名", "Title"), lang.T("價格 (£)", "Price (£)"), lang.T("評分", "Rating"),
            lang.T("星等", "Stars"), lang.T("庫存狀態", "Availability"),
        };
        if (includeStockCount) headers.Add(lang.T("庫存數量", "Stock Qty"));
        headers.Add(lang.T("網址", "URL"));

        for (var c = 0; c < headers.Count; c++)
            ws.Cell(1, c + 1).Value = headers[c];

        for (var i = 0; i < books.Count; i++)
        {
            var b = books[i];
            var row = i + 2;
            var col = 1;
            ws.Cell(row, col++).Value = i + 1;
            ws.Cell(row, col++).Value = b.Title;
            ws.Cell(row, col++).Value = b.Price;
            ws.Cell(row, col++).Value = b.Rating;
            ws.Cell(row, col++).Value = new string('★', b.Rating) + new string('☆', 5 - b.Rating);
            ws.Cell(row, col++).Value = b.Availability;
            if (includeStockCount)
                ws.Cell(row, col++).Value = b.StockCount is int n ? n : Blank.Value;

            var urlCell = ws.Cell(row, col);
            urlCell.Value = b.Url;
            if (Uri.TryCreate(b.Url, UriKind.Absolute, out var uri))
                urlCell.SetHyperlink(new XLHyperlink(uri));
        }

        var lastRow = Math.Max(books.Count + 1, 1);
        var lastCol = headers.Count;

        // 標題列：粗體、底色、置中、凍結、篩選
        var header = ws.Range(1, 1, 1, lastCol);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#305496");
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.SheetView.FreezeRows(1);
        if (books.Count > 0)
            ws.Range(1, 1, lastRow, lastCol).SetAutoFilter();

        // 數字格式與對齊
        ws.Column(3).Style.NumberFormat.Format = "#,##0.00";
        ws.Column(4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        if (books.Count > 0)
            ws.Range(2, 5, lastRow, 5).Style.Font.FontColor = XLColor.FromHtml("#C65911");

        ws.Columns(1, lastCol).AdjustToContents();
        foreach (var column in ws.Columns(1, lastCol))
        {
            // 中文標題常被估得太窄，加上篩選箭頭會被遮住，設最小欄寬
            var min = column.ColumnNumber() == 1 ? 6 : 12;
            if (column.Width < min) column.Width = min;
        }
        // 書名、網址太長時限制欄寬，避免整張表被撐開
        if (ws.Column(2).Width > 60) ws.Column(2).Width = 60;
        if (ws.Column(lastCol).Width > 50) ws.Column(lastCol).Width = 50;
    }

    private static void WriteSummarySheet(IXLWorksheet ws, IReadOnlyList<Book> books, DateTime crawledAt, Lang lang)
    {
        var rows = new (string Label, XLCellValue Value, string? Format)[]
        {
            (lang.T("擷取時間", "Scraped at"), crawledAt, "yyyy-mm-dd hh:mm:ss"),
            (lang.T("資料來源", "Source"), "https://books.toscrape.com", null),
            (lang.T("書籍總數", "Total books"), books.Count, "#,##0"),
            (lang.T("平均價格 (£)", "Average price (£)"), books.Count > 0 ? books.Average(b => b.Price) : 0m, "#,##0.00"),
            (lang.T("最高價格 (£)", "Highest price (£)"), books.Count > 0 ? books.Max(b => b.Price) : 0m, "#,##0.00"),
            (lang.T("最低價格 (£)", "Lowest price (£)"), books.Count > 0 ? books.Min(b => b.Price) : 0m, "#,##0.00"),
            (lang.T("5 星書籍數", "5-star books"), books.Count(b => b.Rating == 5), "#,##0"),
        };

        for (var i = 0; i < rows.Length; i++)
        {
            var (label, value, format) = rows[i];
            ws.Cell(i + 1, 1).Value = label;
            var cell = ws.Cell(i + 1, 2);
            cell.Value = value;
            if (format is not null) cell.Style.NumberFormat.Format = format;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        }

        ws.Column(1).Style.Font.Bold = true;
        ws.Column(1).Style.Fill.BackgroundColor = XLColor.FromHtml("#D9E1F2");
        ws.Columns(1, 2).AdjustToContents();
        if (ws.Column(1).Width < 16) ws.Column(1).Width = 16;
    }
}
