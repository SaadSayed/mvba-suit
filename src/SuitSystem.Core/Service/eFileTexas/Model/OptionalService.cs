using System;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class OptionalService : IOptionalService
    {
        public string Code { get; set; }
        public int? Multiplier { get; set; }
    }
}