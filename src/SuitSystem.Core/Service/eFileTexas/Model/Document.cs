using System;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class Document : IDocument
    {
        public string Title { get; set; }
        public string FilePath { get; set; }
        public string UniqueId { get; set; }
        public string FilingCode { get; set; }
        public IOptionalService[] OptionalServices { get; set; }
        public string DocumentTypeCode { get; set; }
        public string BinaryCategoryCode { get; set; }
        public string FileName { get; set; }
    }
}