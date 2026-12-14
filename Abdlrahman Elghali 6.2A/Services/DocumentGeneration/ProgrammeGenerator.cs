using Abdlrahman_Elghali_6._2A.Services.PosterLayouts;
using Domain;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;

namespace Abdlrahman_Elghali_6._2A.Services.DocumentGeneration
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            using var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            try
            {
                var headerBrush = new XSolidBrush(XColor.FromArgb(30, 41, 59));
                var rowAltBrush = new XSolidBrush(XColor.FromArgb(241, 245, 249));
                var titleFont = new XFont("Arial", 22, XFontStyleEx.Bold);
                var subHeaderFont = new XFont("Arial", 11, XFontStyleEx.Regular);
                var sectionFont = new XFont("Arial", 13, XFontStyleEx.Bold);
                var tableHeaderFont = new XFont("Arial", 10, XFontStyleEx.Bold);
                var cellFont = new XFont("Arial", 10, XFontStyleEx.Regular);

                // Top event header block
                gfx.DrawRectangle(headerBrush, 0, 0, page.Width.Point, 130);
                gfx.DrawString("OFFICIAL EVENT PROGRAMME", new XFont("Arial", 10, XFontStyleEx.Bold), XBrushes.LightSkyBlue,
                    new XRect(45, 25, page.Width.Point - 90, 18), XStringFormats.TopLeft);
                gfx.DrawString(eventItem.Title, titleFont, XBrushes.White,
                    new XRect(45, 48, page.Width.Point - 90, 35), XStringFormats.TopLeft);
                gfx.DrawString($"{eventItem.Date:dddd, dd MMMM yyyy}  |  {eventItem.Venue}  |  Organiser: {eventItem.Organiser}",
                    subHeaderFont, XBrushes.WhiteSmoke,
                    new XRect(45, 92, page.Width.Point - 90, 22), XStringFormats.TopLeft);

              
                double y = 150;
                gfx.DrawString($"Category: {eventItem.Category}    |    Ticket Price: €{eventItem.TicketPrice:F2}    |    Capacity: {eventItem.Capacity}",
                    tableHeaderFont, XBrushes.DarkSlateGray,
                    new XRect(45, y, page.Width.Point - 90, 20), XStringFormats.TopLeft);

                y += 26;
                var tf = new XTextFormatter(gfx) { Alignment = XParagraphAlignment.Left };
                tf.DrawString(eventItem.Description, cellFont, XBrushes.Black,
                    new XRect(45, y, page.Width.Point - 90, 55));

               
                y += 68;
                gfx.DrawString("SCHEDULE & SESSIONS TIMETABLE", sectionFont, headerBrush,
                    new XRect(45, y, page.Width.Point - 90, 24), XStringFormats.TopLeft);
                y += 28;

               
                double tableWidth = page.Width.Point - 90;
                gfx.DrawRectangle(headerBrush, 45, y, tableWidth, 26);
                gfx.DrawString("Time", tableHeaderFont, XBrushes.White, new XRect(52, y + 6, 105, 18), XStringFormats.TopLeft);
                gfx.DrawString("Session Title", tableHeaderFont, XBrushes.White, new XRect(160, y + 6, 175, 18), XStringFormats.TopLeft);
                gfx.DrawString("Speaker", tableHeaderFont, XBrushes.White, new XRect(340, y + 6, 115, 18), XStringFormats.TopLeft);
                gfx.DrawString("Room", tableHeaderFont, XBrushes.White, new XRect(460, y + 6, 85, 18), XStringFormats.TopLeft);
                y += 26;

                var orderedSessions = eventItem.Sessions.OrderBy(s => s.StartTime).ToList();
                if (orderedSessions.Count == 0)
                {
                    gfx.DrawString("No sessions have been added to this event yet.", cellFont, XBrushes.Gray,
                        new XRect(52, y + 10, tableWidth, 22), XStringFormats.TopLeft);
                }
                else
                {
                    for (int i = 0; i < orderedSessions.Count; i++)
                    {
                        if (y > page.Height.Point - 70)
                        {
                            page = document.AddPage();
                            gfx.Dispose();
                            gfx = XGraphics.FromPdfPage(page);
                            y = 50;
                        }

                        var session = orderedSessions[i];
                        if (i % 2 == 1)
                        {
                            gfx.DrawRectangle(rowAltBrush, 45, y, tableWidth, 26);
                        }

                        var timeRange = $"{session.StartTime:HH:mm} - {session.EndTime:HH:mm}";
                        gfx.DrawString(timeRange, cellFont, XBrushes.Black, new XRect(52, y + 6, 105, 18), XStringFormats.TopLeft);
                        gfx.DrawString(session.Title, cellFont, XBrushes.Black, new XRect(160, y + 6, 175, 18), XStringFormats.TopLeft);
                        gfx.DrawString(session.Speaker, cellFont, XBrushes.Black, new XRect(340, y + 6, 115, 18), XStringFormats.TopLeft);
                        gfx.DrawString(session.Room, cellFont, XBrushes.Black, new XRect(460, y + 6, 85, 18), XStringFormats.TopLeft);

                        gfx.DrawLine(new XPen(XColors.LightGray, 0.5), 45, y + 26, 45 + tableWidth, y + 26);
                        y += 26;
                    }
                }
            }


            finally
            {
                gfx.Dispose();
            }

            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }
    }
}