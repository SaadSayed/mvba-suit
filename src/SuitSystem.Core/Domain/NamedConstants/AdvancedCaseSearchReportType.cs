using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class AdvancedCaseSearchReportType : NamedConstant<AdvancedCaseSearchReportType>
    {
        [DefaultKey]
        public static readonly AdvancedCaseSearchReportType CaseList = new AdvancedCaseSearchReportType("caselist", "Case List");
        public static readonly AdvancedCaseSearchReportType CitationList = new AdvancedCaseSearchReportType("citationlist", "Citation List");

        private AdvancedCaseSearchReportType(string key, string description)
        {
            Description = description;
            Add(key, this);
        }
        public string Description { get; }
    }
}