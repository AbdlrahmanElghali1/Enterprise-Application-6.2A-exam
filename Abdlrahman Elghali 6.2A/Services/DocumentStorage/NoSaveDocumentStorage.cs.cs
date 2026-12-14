namespace Abdlrahman_Elghali_6._2A.Services.DocumentStorage
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            
            return Convert.ToBase64String(pdfBytes);
        }
    }
}