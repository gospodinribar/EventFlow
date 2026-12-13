using Common.Models;
using EventFlow.Services.PosterLayouts;

namespace EventFlow.Services.DocumentGeneration
{
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            if(layoutStrategy == null)
            {
                throw new ArgumentNullException(nameof(layoutStrategy));
            }
            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}
