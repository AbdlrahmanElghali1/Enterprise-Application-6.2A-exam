namespace Abdlrahman_Elghali_6._2A.Services.DocumentStorage
{
    public class HostedDocumentStorage : IDocumentStorage
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HostedDocumentStorage(
            IWebHostEnvironment environment,
            IHttpContextAccessor httpContextAccessor)
        {
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
        }



        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            
            var webRoot = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var folderPath = Path.Combine(webRoot, "documents");
            Directory.CreateDirectory(folderPath);

            var safeFileName = Path.GetFileName(fileName);
            if (!safeFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                safeFileName += ".pdf";
            }

            var fullFilePath = Path.Combine(folderPath, safeFileName);
            File.WriteAllBytes(fullFilePath, pdfBytes);

            var request = _httpContextAccessor.HttpContext?.Request;
            if (request != null)
            {
                return $"{request.Scheme}://{request.Host}/documents/{safeFileName}";
            }

            return $"/documents/{safeFileName}";
        }
    }
}