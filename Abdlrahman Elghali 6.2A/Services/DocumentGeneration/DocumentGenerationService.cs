using Abdlrahman_Elghali_6._2A.Services.DocumentStorage;
using Abdlrahman_Elghali_6._2A.Services.PosterLayouts;
using Domain;

namespace Abdlrahman_Elghali_6._2A.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private readonly IDocumentStorage _documentStorage;
        private readonly EventDocumentFactory _documentFactory;

        
        public DocumentGenerationService(
            IDocumentStorage documentStorage,
            EventDocumentFactory documentFactory)
        {
            _documentStorage = documentStorage;
            _documentFactory = documentFactory;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.SaveDocument(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {
            IDocumentGenerator generator = _documentFactory.CreateGenerator(documentType);

            IPosterLayoutStrategy? layoutStrategy = null;
            if (documentType.Equals("poster", StringComparison.OrdinalIgnoreCase))
            {
                layoutStrategy = SelectPosterLayoutStrategy(layout);
            }

            return generator.Generate(eventItem, layoutStrategy);
        }

        private static IPosterLayoutStrategy SelectPosterLayoutStrategy(string? layout)
        {
            return layout?.Trim().ToLowerInvariant() switch
            {
                "minimal" => new MinimalLayoutStrategy(),
                "conference" => new ConferenceLayoutStrategy(),
                _ => new ProfessionalLayoutStrategy()
            };
        }
    }
}