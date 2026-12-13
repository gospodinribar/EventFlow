namespace EventFlow.Services.DocumentStorage
{
    public class HostedDocumentStorage : IDocumentStorage
    {
        private IWebHostEnvironment _host;

        public HostedDocumentStorage(IWebHostEnvironment host)
        {
            _host = host;
        }
        public string StoreDocument(byte[] pdfBytes, string fileName)
        {
            string folderPath = Path.Combine(_host.WebRootPath, "documents");

            Directory.CreateDirectory(folderPath);

            string absolutePath = Path.Combine(folderPath, fileName);

            File.WriteAllBytes(absolutePath, pdfBytes);

            string relativePath = "/documents/" + fileName;

            return relativePath;
        }
    }
}
