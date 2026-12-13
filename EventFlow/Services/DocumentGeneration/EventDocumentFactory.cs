using Common.Interfaces;

namespace EventFlow.Services.DocumentGeneration
{
    public class EventDocumentFactory
    {
        private IEventRepository _repo;

        public EventDocumentFactory(IEventRepository repo)
        {
            _repo = repo;
        }

        public IDocumentGenerator CreateGenerator(string documentType)
        {
            if(documentType == "poster")
            {
                return new PosterGenerator();
            }
            else if (documentType == "programme")
            {
                return new ProgrammeGenerator(_repo);
            }
            else
            {
                throw new ArgumentException("Invalid document type");
            }
        }
    }
}
