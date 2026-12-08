namespace ScraperDemo;

/// <summary>Excel 與主控台訊息的輸出語言；抓回來的網站資料不翻譯。</summary>
public sealed record Lang(bool IsEnglish)
{
    public static readonly Lang Zh = new(false);
    public static readonly Lang En = new(true);

    public string T(string zh, string en) => IsEnglish ? en : zh;
}
