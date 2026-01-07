using System.Collections.Generic;

namespace SuitSystem.Core.Service.eFileTexas.Model
{

    public class EFileTexasFilingCodeConfigurationModel
    {
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> CaseTypes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> EFileTexasDocumentTypeCodes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> FilingCodes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> CourtCodes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> CaseCategoryCodes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<string> CaseTypeCodes { get; } = new List<string>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<int> LegalDocuments { get; } = new List<int>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<int> Counties { get; } = new List<int>();
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public List<int> StateCourts { get; } = new List<int>();
    }
}