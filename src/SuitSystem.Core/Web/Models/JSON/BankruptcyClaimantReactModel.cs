using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyClaimantReactModel
    {
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("","");
        public bool IsFullClaimant { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ClientNoticeStatus { get; set; } = new KeyAndDescriptionReactModel(ClientNoticeStatusType.GetDefault());
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string BankruptcyCaseId { get; set; } = "";
        [TsNotNull, NotNull]
        public IList<string> BankruptcyClaimIds { get; set; } = new List<string>();
        public bool IsActive { get; set; }
        public bool CanBeDeleted { get; set; }
        [TsNotNull, NotNull]
        public IList<LabelValueReactModel> Summaries { get; set; } = new List<LabelValueReactModel>();
    }
}