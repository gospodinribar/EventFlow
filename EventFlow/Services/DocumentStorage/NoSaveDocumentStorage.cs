namespace EventFlow.Services.DocumentStorage
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string StoreDocument(byte[] pdfBytes, string fileName)
        {
            return Convert.ToBase64String(pdfBytes);
        }
    }
}
