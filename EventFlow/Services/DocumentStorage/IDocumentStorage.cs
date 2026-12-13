using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace EventFlow.Services.DocumentStorage
{
    public interface IDocumentStorage
    {
        string StoreDocument(byte[] pdfBytes, string fileName);
    }
}
