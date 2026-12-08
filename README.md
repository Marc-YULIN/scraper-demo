English | [繁體中文](README.zh-TW.md)

# scraper-demo: Web Scraping to Excel

[![CI](https://github.com/Marc-YULIN/scraper-demo/actions/workflows/ci.yml/badge.svg)](https://github.com/Marc-YULIN/scraper-demo/actions/workflows/ci.yml) ![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![License: MIT](https://img.shields.io/badge/license-MIT-green)

C# / .NET 10 web scraper demo: crawls a practice site page by page and exports a formatted Excel workbook.

A scraper demo written in C# / .NET: it pages through a site automatically, collects book data (title, price, rating, stock), and turns it into a ready-to-use Excel file.

## What problem does it solve?

- Copying data from a website into Excel by hand every day is slow and easy to get wrong
- You want to track public information regularly (product prices, announcements, job listings), but the data is spread across many pages
- The scraped data is messy and needs more time to clean up

This tool does it all in one run: **scrape → clean → export a formatted Excel file**.

## Sample run

```text
Scraping https://books.toscrape.com/catalogue/page-1.html
Page limit: 3 | Stock from detail pages: yes | Delay between requests: 1 s

[Page  1] 20 books, 20 in total
[Page  2] 20 books, 40 in total
[Page  3] 20 books, 60 in total

Getting stock from 60 detail pages (about 60 s)...
  Detail page 20/60
  Detail page 40/60
  Detail page 60/60

Done: 60 books in 01:04
Output file: books.xlsx
```

The resulting `books.xlsx`:

![books.xlsx book list sheet (first 15 rows)](docs/images/en/scraper-excel.png)

| Sheet | Contents |
|---|---|
| Books | Title, price, rating (number + ★), stock status, stock quantity, and a clickable URL; header row frozen, filters enabled, column widths auto-fitted |
| Summary | Scrape time, total number of books, average / highest / lowest price, number of 5-star books |

## Key features

- **Polite crawling**: at least 1 second between requests and a fixed User-Agent, so the site is not burdened
- **Automatic retries**: connection errors, timeouts, 5xx and 429 responses are retried 3 times (after 2, 4 and 8 seconds); errors such as 404 are not retried
- **Automatic pagination**: follows the "next page" link to the last page, or limit the number of pages with `--pages`
- **Data cleaning**: prices converted to numbers, star ratings converted to 1–5, and the "Â£" garbled text caused by the site's encoding is handled
- **Interruptions don't waste work**: pressing Ctrl+C stops the scrape, but the data already collected is still saved to Excel
- **Tested**: 17 unit tests cover the parsing logic, the retry mechanism and the Excel export

## How to run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/Marc-YULIN/scraper-demo.git
cd scraper-demo

# Scrape the first 3 pages (about 3 seconds)
dotnet run --project src/ScraperDemo -- --lang en --pages 3

# Scrape the first 2 pages and open each book's detail page to get the stock quantity
dotnet run --project src/ScraperDemo -- --lang en --pages 2 --details --output sample.xlsx

# Run the tests
dotnet test
```

| Option | Description |
|---|---|
| `--pages <N>` | Scrape only the first N pages (20 books per page); by default all 50 pages are scraped |
| `--details` | Open each book's detail page to get the "stock quantity"; adds 1 second per book |
| `--output <file name>` | Output file name; defaults to `books.xlsx` |
| `--lang <zh\|en>` | Language of the Excel file and messages; defaults to `zh` (Chinese) |

## Project structure

```text
src/ScraperDemo/
  Program.cs              Command-line options, flow control, Ctrl+C handling
  PoliteHttpClient.cs     Request interval, User-Agent, retries
  BookPageParser.cs       Parses list pages and detail pages with AngleSharp
  ExcelExporter.cs        Exports a formatted Excel file with ClosedXML
tests/ScraperDemo.Tests/  Unit tests (xUnit)
```

Packages used: [AngleSharp](https://github.com/AngleSharp/AngleSharp) (HTML parsing), [ClosedXML](https://github.com/ClosedXML/ClosedXML) (Excel; MIT license, free for commercial use).

## What it can be customized into

- **Price comparison / price tracking**: scrape competitor prices every day and notify you when a price changes
- **Public information roundups**: turn government announcements, tenders, job listings and event information into tables
- **Product list preparation**: convert product data from a supplier's website into an Excel / CSV file ready for listing
- **Scheduled runs**: with Windows Task Scheduler, produce a report at a fixed time every day and send it by email or LINE
- **Dynamic websites**: for sites where the data only appears after JavaScript runs, [Playwright for .NET](https://playwright.dev/dotnet/) can be used instead

## Notes

- The target site of this demo, [books.toscrape.com](https://books.toscrape.com), is a site made specifically for practicing web scraping
- In real projects, only public data that is permitted to be scraped is collected: no bypassing logins, no cracking CAPTCHAs, no collecting personal data, and the site's terms of use are respected

## License

[MIT](LICENSE)
