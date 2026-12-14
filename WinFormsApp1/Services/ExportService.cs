using System.Data;
using System.Drawing.Printing;
using System.Text;

namespace GAI.Services;

/// <summary>Экспорт отчётов в CSV / Excel (HTML) и печать.</summary>
public static class ExportService
{
    public static void ToCsv(DataTable table, string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", table.Columns.Cast<DataColumn>().Select(c => Escape(c.ColumnName))));
        foreach (DataRow row in table.Rows)
            sb.AppendLine(string.Join(";", table.Columns.Cast<DataColumn>().Select(c => Escape(Convert.ToString(row[c])))));
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
    }

    public static void ToExcelHtml(DataTable table, string path, string title)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<html><head><meta charset='utf-8'><title>" + Html(title) + "</title>");
        sb.AppendLine("<style>body{font-family:Segoe UI,Arial;font-size:12px}h2{color:#16324F}" +
                      "table{border-collapse:collapse}th{background:#EEF3F9;border:1px solid #C9D3DF;padding:6px;text-align:left}" +
                      "td{border:1px solid #DDE4EC;padding:5px}tr:nth-child(even) td{background:#F9FBFD}</style></head><body>");
        sb.AppendLine("<h2>" + Html(title) + "</h2>");
        sb.AppendLine("<p>Сформировано: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "</p>");
        sb.AppendLine("<table><thead><tr>");
        foreach (DataColumn c in table.Columns) sb.AppendLine("<th>" + Html(c.ColumnName) + "</th>");
        sb.AppendLine("</tr></thead><tbody>");
        foreach (DataRow row in table.Rows)
        {
            sb.AppendLine("<tr>");
            foreach (DataColumn c in table.Columns) sb.AppendLine("<td>" + Html(Convert.ToString(row[c])) + "</td>");
            sb.AppendLine("</tr>");
        }
        sb.AppendLine("</tbody></table></body></html>");
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    public static void Print(DataTable table, string title)
    {
        var doc = new PrintDocument { DefaultPageSettings = { Landscape = true, Margins = new Margins(30, 30, 30, 30) } };
        var rowIndex = 0;
        var columnWidths = new int[table.Columns.Count];

        doc.BeginPrint += (_, _) => rowIndex = 0;
        doc.PrintPage += (_, e) =>
        {
            var g = e.Graphics;
            var y = 20f;
            using var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            using var headFont = new Font("Segoe UI", 8, FontStyle.Bold);
            using var cellFont = new Font("Segoe UI", 8);
            g.DrawString(title, titleFont, Brushes.Black, 20, y);
            y += 30;
            g.DrawString("Сформировано: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), cellFont, Brushes.Gray, 20, y);
            y += 22;

            var usable = e.MarginBounds.Width - 40;
            if (columnWidths.All(w => w == 0))
            {
                var per = Math.Max(60, usable / table.Columns.Count);
                for (var i = 0; i < columnWidths.Length; i++) columnWidths[i] = per;
            }

            var x = 20f;
            for (var i = 0; i < table.Columns.Count; i++)
            {
                g.DrawString(table.Columns[i].ColumnName, headFont, Brushes.Black, new RectangleF(x, y, columnWidths[i], 18));
                x += columnWidths[i];
            }
            y += 18;
            g.DrawLine(Pens.Gray, 20, y, 20 + usable, y);
            y += 6;

            while (rowIndex < table.Rows.Count)
            {
                if (y > e.MarginBounds.Bottom - 30)
                {
                    e.HasMorePages = true;
                    return;
                }
                x = 20f;
                for (var i = 0; i < table.Columns.Count; i++)
                {
                    var text = Convert.ToString(table.Rows[rowIndex][i]);
                    g.DrawString(text, cellFont, Brushes.Black, new RectangleF(x, y, columnWidths[i], 18));
                    x += columnWidths[i];
                }
                y += 18;
                rowIndex++;
            }
        };

        using var preview = new PrintPreviewDialog { Document = doc, Width = 1100, Height = 750 };
        preview.ShowDialog();
    }

    private static string Escape(string value)
    {
        value ??= "";
        return value.Contains(';') || value.Contains('"') || value.Contains('\n')
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }

    private static string Html(string value) =>
        (value ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
