using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Work.Services;

public static class ReportExportService
{
    public static void ExportExcel(string filePath, IEnumerable<(string Metric, string Value, string Change)> rows)
    {
        using var file = File.Create(filePath);
        using var archive = new ZipArchive(file, ZipArchiveMode.Create);

        WriteEntry(archive, "[Content_Types].xml", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>
            """);
        WriteEntry(archive, "_rels/.rels", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>
            """);
        WriteEntry(archive, "xl/workbook.xml", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="Отчёт" sheetId="1" r:id="rId1"/></sheets></workbook>
            """);
        WriteEntry(archive, "xl/_rels/workbook.xml.rels", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/></Relationships>
            """);

        var sheet = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");
        var rowNumber = 1;
        AppendRow(sheet, rowNumber++, ["Показатель", "Значение", "Изменение"]);
        foreach (var row in rows)
            AppendRow(sheet, rowNumber++, [row.Metric, row.Value, row.Change]);
        sheet.Append("</sheetData></worksheet>");
        WriteEntry(archive, "xl/worksheets/sheet1.xml", sheet.ToString());
    }

    public static void ExportPdf(string filePath, string title, IEnumerable<(string Metric, string Value, string Change)> rows)
    {
        var reportRows = rows.ToList();
        const int pixelWidth = 1240;
        const int pixelHeight = 1754;
        var visual = new DrawingVisual();
        using (var drawing = visual.RenderOpen())
        {
            drawing.DrawRectangle(Brushes.White, null, new Rect(0, 0, pixelWidth, pixelHeight));
            var y = 90d;
            DrawText(drawing, title, 42, 70, y);
            y += 100;
            DrawText(drawing, DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.GetCultureInfo("ru-RU")), 22, 70, y);
            y += 90;
            DrawText(drawing, "Показатель", 22, 70, y);
            DrawText(drawing, "Значение", 22, 710, y);
            DrawText(drawing, "Изменение", 22, 950, y);
            y += 28;
            drawing.DrawLine(new Pen(Brushes.DarkSlateGray, 2), new Point(70, y), new Point(1170, y));
            y += 34;

            foreach (var row in reportRows)
            {
                DrawText(drawing, row.Metric, 22, 70, y);
                DrawText(drawing, row.Value, 22, 710, y);
                DrawText(drawing, row.Change, 22, 950, y);
                y += 54;
            }
        }

        var bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new JpegBitmapEncoder { QualityLevel = 90 };
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var imageStream = new MemoryStream();
        encoder.Save(imageStream);
        WritePdf(filePath, imageStream.ToArray(), pixelWidth, pixelHeight);
    }

    private static void DrawText(DrawingContext drawing, string text, double fontSize, double x, double y)
    {
        var formattedText = new FormattedText(
            text,
            CultureInfo.GetCultureInfo("ru-RU"),
            FlowDirection.LeftToRight,
            new Typeface("Arial"),
            fontSize,
            Brushes.Black,
            1);
        drawing.DrawText(formattedText, new Point(x, y));
    }

    private static void AppendRow(StringBuilder sheet, int rowNumber, IReadOnlyList<string> values)
    {
        sheet.Append("<row r=\"").Append(rowNumber).Append("\">");
        for (var index = 0; index < values.Count; index++)
        {
            var column = (char)('A' + index);
            sheet.Append("<c r=\"").Append(column).Append(rowNumber).Append("\" t=\"inlineStr\"><is><t xml:space=\"preserve\">")
                .Append(System.Security.SecurityElement.Escape(values[index]))
                .Append("</t></is></c>");
        }
        sheet.Append("</row>");
    }

    private static void WriteEntry(ZipArchive archive, string name, string content)
    {
        var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
        using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        writer.Write(content.Trim());
    }

    private static void WritePdf(string filePath, byte[] jpeg, int imageWidth, int imageHeight)
    {
        using var output = File.Create(filePath);
        var offsets = new List<long> { 0 };
        WriteAscii(output, "%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");

        WriteObject(output, offsets, 1, "<< /Type /Catalog /Pages 2 0 R >>");
        WriteObject(output, offsets, 2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
        WriteObject(output, offsets, 3, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595.28 841.89] /Resources << /XObject << /Im0 4 0 R >> >> /Contents 5 0 R >>");
        offsets.Add(output.Position);
        WriteAscii(output, $"4 0 obj\n<< /Type /XObject /Subtype /Image /Width {imageWidth} /Height {imageHeight} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpeg.Length} >>\nstream\n");
        output.Write(jpeg);
        WriteAscii(output, "\nendstream\nendobj\n");

        var pageContent = Encoding.ASCII.GetBytes("q\n595.28 0 0 841.89 0 0 cm\n/Im0 Do\nQ\n");
        offsets.Add(output.Position);
        WriteAscii(output, $"5 0 obj\n<< /Length {pageContent.Length} >>\nstream\n");
        output.Write(pageContent);
        WriteAscii(output, "endstream\nendobj\n");

        var xrefOffset = output.Position;
        WriteAscii(output, "xref\n0 6\n0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1))
            WriteAscii(output, $"{offset:0000000000} 00000 n \n");
        WriteAscii(output, $"trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
    }

    private static void WriteObject(Stream output, List<long> offsets, int number, string content)
    {
        offsets.Add(output.Position);
        WriteAscii(output, $"{number} 0 obj\n{content}\nendobj\n");
    }

    private static void WriteAscii(Stream output, string text)
        => output.Write(Encoding.Latin1.GetBytes(text));
}
