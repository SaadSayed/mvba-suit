using System.Collections.Generic;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    public class EFileTexasPartyTypeConfigurationModel
    {
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> CaseTypes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global

        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> PartyTypeCodes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> PartyTypes { get; } = new List<string>();
    }
}