using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyCaseListingReactModel
    {
        [TsNotNull, NotNull]
        public string BaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalClaimed { get; set; } = "";
        [TsNotNull, NotNull]
        public string DateFiled { get; set; } = "";
        [TsNotNull, NotNull]
        public string CaseNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CaseStatus { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string CaseStatusDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string Court { get; set; } = "";
        [TsNotNull, NotNull]
        public string DateCreated { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<string> Claimants { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public IList<string> Debtors { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public string ChapterType { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<BankruptcyCaseListingClaimDetailReact> Claims { get; set; } = new List<BankruptcyCaseListingClaimDetailReact>();
        [TsNotNull, NotNull]
        public IList<BankruptcyCaseListingObjectionDetailReact> Objections { get; set; } = new List<BankruptcyCaseListingObjectionDetailReact>();
        [TsNotNull, NotNull]
        public string CaseAlert { get; set; } = "";
    }

    [ExportTsInterface]
    public class BankruptcyCaseListingClaimDetailReact
    {
        [TsNotNull, NotNull]
        public string Description { get; set; } = "";
        [TsNotNull, NotNull]
        public string Date { get; set; } = "";
    }
    [ExportTsInterface]
    public class BankruptcyCaseListingObjectionDetailReact
    {
        [TsNotNull, NotNull]
        public string Description { get; set; } = "";
        [TsNotNull, NotNull]
        public string Date { get; set; } = "";
    }
}