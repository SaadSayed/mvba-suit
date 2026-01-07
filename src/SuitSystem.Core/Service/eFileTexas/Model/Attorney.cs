using System;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class Attorney : IAttorney
    {
        public string BarNumber { get; set; }
        public string Guid { get; set; }
        public string ServiceContactGuid { get; set; }
    }
}