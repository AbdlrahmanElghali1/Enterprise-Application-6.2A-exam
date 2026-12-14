using Domain;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;

namespace Abdlrahman_Elghali_6._2A.Services.PosterLayouts
{
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            using var document = new PdfDocument();
            var page = document.AddPage();
            using var gfx = XGraphics.FromPdfPage(page);

            
            var navyPen = new XPen(XColor.FromArgb(20, 45, 85), 3);
            var goldPen = new XPen(XColor.FromArgb(180, 145, 60), 1.5);
            gfx.DrawRectangle(navyPen, 35, 35, page.Width.Point - 70, page.Height.Point - 70);
            gfx.DrawRectangle(goldPen, 43, 43, page.Width.Point - 86, page.Height.Point - 86);

            var categoryFont = new XFont("Times New Roman", 12, XFontStyleEx.Bold);
            var titleFont = new XFont("Times New Roman", 28, XFontStyleEx.Bold);
            var subTitleFont = new XFont("Times New Roman", 14, XFontStyleEx.Italic);
            var bodyFont = new XFont("Times New Roman", 13, XFontStyleEx.Regular);
            var labelFont = new XFont("Times New Roman", 13, XFontStyleEx.Bold);

          
            gfx.DrawString(eventItem.Category.ToUpper(), categoryFont, XBrushes.DarkGoldenrod,
                new XRect(0, 80, page.Width.Point, 25), XStringFormats.TopCenter);

            gfx.DrawString(eventItem.Title, titleFont, XBrushes.MidnightBlue,
                new XRect(60, 115, page.Width.Point - 120, 60), XStringFormats.TopCenter);

            gfx.DrawString($"Presented by {eventItem.Organiser}", subTitleFont, XBrushes.DimGray,
                new XRect(60, 180, page.Width.Point - 120, 30), XStringFormats.TopCenter);

            gfx.DrawLine(goldPen, 120, 220, page.Width.Point - 120, 220);

           
            var tf = new XTextFormatter(gfx) { Alignment = XParagraphAlignment.Center };
            tf.DrawString(eventItem.Description, bodyFont, XBrushes.Black,
                new XRect(75, 245, page.Width.Point - 150, 180));

            gfx.DrawLine(goldPen, 120, 445, page.Width.Point - 120, 445);

           
            double y = 475;
            gfx.DrawString($"Date & Time: {eventItem.Date:dddd, dd MMMM yyyy 'at' HH:mm}", labelFont, XBrushes.MidnightBlue,
                new XRect(60, y, page.Width.Point - 120, 25), XStringFormats.TopCenter);
            y += 35;
            gfx.DrawString($"Venue: {eventItem.Venue}", labelFont, XBrushes.MidnightBlue,
                new XRect(60, y, page.Width.Point - 120, 25), XStringFormats.TopCenter);
            y += 35;
            gfx.DrawString($"Admission: €{eventItem.TicketPrice:F2}", labelFont, XBrushes.DarkGoldenrod,
                new XRect(60, y, page.Width.Point - 120, 25), XStringFormats.TopCenter);

            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }
    }
}