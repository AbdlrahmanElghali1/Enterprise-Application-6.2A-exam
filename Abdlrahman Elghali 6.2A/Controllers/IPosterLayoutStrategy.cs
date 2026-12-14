using Domain;

namespace Abdlrahman_Elghali_6._2A.Services.PosterLayouts
{
    public interface IPosterLayoutStrategy
    {
        byte[] GeneratePoster(Event eventItem);
    }
}