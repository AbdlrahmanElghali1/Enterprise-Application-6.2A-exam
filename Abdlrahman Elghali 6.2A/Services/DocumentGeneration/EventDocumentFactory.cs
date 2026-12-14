namespace Abdlrahman_Elghali_6._2A.Services.DocumentGeneration
{
    public class EventDocumentFactory
    {
        public IDocumentGenerator CreateGenerator(string documentType)
        {
            return documentType?.Trim().ToLowerInvariant() switch
            {
                "poster" => new PosterGenerator(),
                "programme" => new ProgrammeGenerator(),
                _ => throw new ArgumentException($"Unsupported document type: {documentType}", nameof(documentType))
            };
        }
    }
}