using Domain;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;

namespace Abdlrahman_Elghali_6._2A.Services.PosterLayouts
{
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            using var document = new PdfDocument();
            var page = document.AddPage();
            using var gfx = XGraphics.FromPdfPage(page);

            
            var headerBrush = new XSolidBrush(XColor.FromArgb(15, 98, 254));
            var accentBrush = new XSolidBrush(XColor.FromArgb(240, 245, 255));
            gfx.DrawRectangle(headerBrush, 0, 0, page.Width.Point, 210);

            var badgeFont = new XFont("Arial", 11, XFontStyleEx.Bold);
            var titleFont = new XFont("Arial", 30, XFontStyleEx.Bold);
            var organiserFont = new XFont("Arial", 13, XFontStyleEx.Regular);
            var bodyFont = new XFont("Arial", 12, XFontStyleEx.Regular);
            var boxLabelFont = new XFont("Arial", 11, XFontStyleEx.Bold);
            var boxValueFont = new XFont("Arial", 14, XFontStyleEx.Bold);

           
            gfx.DrawString($"[ {eventItem.Category.ToUpper()} ]", badgeFont, XBrushes.LightCyan,
                new XRect(50, 40, page.Width.Point - 100, 22), XStringFormats.TopLeft);

            gfx.DrawString(eventItem.Title, titleFont, XBrushes.White,
                new XRect(50, 72, page.Width.Point - 100, 75), XStringFormats.TopLeft);

            gfx.DrawString($"Organised by {eventItem.Organiser}", organiserFont, XBrushes.WhiteSmoke,
                new XRect(50, 155, page.Width.Point - 100, 25), XStringFormats.TopLeft);

            
            gfx.DrawString("ABOUT THIS EVENT", boxLabelFont, headerBrush,
                new XRect(50, 240, page.Width.Point - 100, 20), XStringFormats.TopLeft);

            var tf = new XTextFormatter(gfx) { Alignment = XParagraphAlignment.Left };
            tf.DrawString(eventItem.Description, bodyFont, XBrushes.Black,
                new XRect(50, 268, page.Width.Point - 100, 190));

           
            gfx.DrawRectangle(accentBrush, 50, 480, page.Width.Point - 100, 140);
            gfx.DrawRectangle(new XPen(XColor.FromArgb(15, 98, 254), 1.5), 50, 480, page.Width.Point - 100, 140);

            gfx.DrawString("DATE & TIME", boxLabelFont, headerBrush, new XRect(70, 498, 250, 18), XStringFormats.TopLeft);
            gfx.DrawString($"{eventItem.Date:dd MMM yyyy • HH:mm}", boxValueFont, XBrushes.Black, new XRect(70, 518, 260, 24), XStringFormats.TopLeft);

            gfx.DrawString("TICKET PRICE", boxLabelFont, headerBrush, new XRect(360, 498, 160, 18), XStringFormats.TopLeft);
            gfx.DrawString($"€{eventItem.TicketPrice:F2}", boxValueFont, XBrushes.Black, new XRect(360, 518, 160, 24), XStringFormats.TopLeft);

            gfx.DrawString("VENUE", boxLabelFont, headerBrush, new XRect(70, 558, 450, 18), XStringFormats.TopLeft);
            gfx.DrawString(eventItem.Venue, boxValueFont, XBrushes.Black, new XRect(70, 578, 450, 24), XStringFormats.TopLeft);

            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }
    }
}