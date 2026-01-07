using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SettingCase2
    {
        public string CaseDetails { get; set; }
        public string NonMvbaClients { get; set; }
        public string CitationByPostingOrPublication { get; set; }
        public string Answers { get; set; }
        public string JudgmentStatus { get; set; }
        public int Id { get; set; }
    }
    public class SettingCaseComponentModel : IAmValidatable // variation of the above
    {
        [TsNull, CanBeNull]
        public string CaseDetails { get; set; }
        [TsNull, CanBeNull]
        public string NonMvbaClients { get; set; }
        [TsNull, CanBeNull]
        public string CitationByPostingOrPublication { get; set; }
        [TsNull, CanBeNull]
        public string Answers { get; set; }
        [TsNull, CanBeNull]
        public string JudgmentStatus { get; set; }
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
    }
}