using Abdlrahman_Elghali_6._2A.Services.PosterLayouts;
using Domain;

namespace Abdlrahman_Elghali_6._2A.Services.DocumentGeneration
{
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            var strategy = layoutStrategy ?? new ProfessionalLayoutStrategy();
            return strategy.GeneratePoster(eventItem);
        }
    }
}