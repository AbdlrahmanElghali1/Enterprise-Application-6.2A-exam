using Domain;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;

namespace Abdlrahman_Elghali_6._2A.Services.PosterLayouts
{
    public class MinimalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            using var document = new PdfDocument();
            var page = document.AddPage();
            using var gfx = XGraphics.FromPdfPage(page);

            var tagFont = new XFont("Arial", 10, XFontStyleEx.Bold);
            var titleFont = new XFont("Arial", 26, XFontStyleEx.Bold);
            var bodyFont = new XFont("Arial", 12, XFontStyleEx.Regular);
            var detailFont = new XFont("Arial", 12, XFontStyleEx.Bold);

            double margin = 65;
            double contentWidth = page.Width.Point - (margin * 2);

           
            gfx.DrawString(eventItem.Category.ToUpper(), tagFont, XBrushes.Gray,
                new XRect(margin, 90, contentWidth, 20), XStringFormats.TopLeft);

            gfx.DrawString(eventItem.Title, titleFont, XBrushes.Black,
                new XRect(margin, 120, contentWidth, 50), XStringFormats.TopLeft);

           
            gfx.DrawLine(new XPen(XColors.Black, 1.5), margin, 180, margin + 80, 180);

           
            var tf = new XTextFormatter(gfx) { Alignment = XParagraphAlignment.Left };
            tf.DrawString(eventItem.Description, bodyFont, XBrushes.DarkSlateGray,
                new XRect(margin, 210, contentWidth, 200));

            
            double y = 460;
            gfx.DrawLine(new XPen(XColors.LightGray, 1), margin, y - 20, page.Width.Point - margin, y - 20);

            gfx.DrawString($"DATE        {eventItem.Date:dd MMM yyyy, HH:mm}", detailFont, XBrushes.Black,
                new XRect(margin, y, contentWidth, 22), XStringFormats.TopLeft);
            y += 28;
            gfx.DrawString($"VENUE      {eventItem.Venue}", detailFont, XBrushes.Black,
                new XRect(margin, y, contentWidth, 22), XStringFormats.TopLeft);
            y += 28;
            gfx.DrawString($"HOST         {eventItem.Organiser}", detailFont, XBrushes.Black,
                new XRect(margin, y, contentWidth, 22), XStringFormats.TopLeft);
            y += 28;
            gfx.DrawString($"TICKET     €{eventItem.TicketPrice:F2}", detailFont, XBrushes.Black,
                new XRect(margin, y, contentWidth, 22), XStringFormats.TopLeft);

            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }
    }
}