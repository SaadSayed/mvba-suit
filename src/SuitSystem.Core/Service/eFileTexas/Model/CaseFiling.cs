using System;
using System.Collections.Generic;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class CaseFiling : ICaseFiling
    {
        public IDocument LeadDocument { get; set; }
        public IList<IDocument> Attachments { get; set; } = new List<IDocument>();
        public string Comment { get; set; }
    }
}