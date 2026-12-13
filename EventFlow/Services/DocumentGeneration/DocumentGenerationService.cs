using Microsoft.IdentityModel.Protocols;
using EventFlow.Services.DocumentStorage;
using Common.Interfaces;
using EventFlow.Services.PosterLayouts;
using Common.Models;

namespace EventFlow.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private IDocumentStorage _docStorage;
        private EventDocumentFactory _factory;

        public DocumentGenerationService(IDocumentStorage docStorage, EventDocumentFactory factory)
        {
            _docStorage = docStorage;
            _factory = factory;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _docStorage.StoreDocument(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {
            IDocumentGenerator generator = _factory.CreateGenerator(documentType);

            IPosterLayoutStrategy? layoutStrategy = null;

            if(documentType == "poster")
            {
                if(layout == "professional")
                {
                    layoutStrategy = new ProfessionalLayoutStrategy();
                }
                else if(layout == "minimal")
                {
                    layoutStrategy = new MinimalLayoutStrategy();
                }
                else if(layout == "conference")
                {
                    layoutStrategy = new ConferenceLayoutStrategy();
                }
                else
                {
                    throw new ArgumentException("Invalid poster layout");
                }
            }

            return generator.Generate(eventItem, layoutStrategy);
        }
    }
}
