using PdfSharp.Fonts;

namespace Abdlrahman_Elghali_6._2A.Services.DocumentGeneration
{
    public class WindowsFontResolver : IFontResolver
    {
        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            var name = familyName.Trim().ToLowerInvariant();

            if (name.Contains("times"))
            {
                if (isBold) return new FontResolverInfo("timesbd.ttf");
                if (isItalic) return new FontResolverInfo("timesi.ttf");
                return new FontResolverInfo("times.ttf");
            }

            if (isBold) return new FontResolverInfo("arialbd.ttf");
            if (isItalic) return new FontResolverInfo("ariali.ttf");
            return new FontResolverInfo("arial.ttf");
        }

        public byte[]? GetFont(string faceName)
        {
            var fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            var fontPath = Path.Combine(fontsFolder, faceName);

            if (File.Exists(fontPath))
            {
                return File.ReadAllBytes(fontPath);
            }

            var fallbackPath = Path.Combine(fontsFolder, "arial.ttf");
            return File.Exists(fallbackPath) ? File.ReadAllBytes(fallbackPath) : null;
        }
    }
}