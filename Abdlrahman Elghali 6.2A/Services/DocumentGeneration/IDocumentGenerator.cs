using Abdlrahman_Elghali_6._2A.Services.PosterLayouts;
using Domain;

namespace Abdlrahman_Elghali_6._2A.Services.DocumentGeneration
{
    public interface IDocumentGenerator
    {
        byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null);
    }
}