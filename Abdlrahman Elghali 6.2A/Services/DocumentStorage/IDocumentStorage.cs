namespace Abdlrahman_Elghali_6._2A.Services.DocumentStorage
{
    public interface IDocumentStorage
    {
        string SaveDocument(byte[] pdfBytes, string fileName);
    }
}