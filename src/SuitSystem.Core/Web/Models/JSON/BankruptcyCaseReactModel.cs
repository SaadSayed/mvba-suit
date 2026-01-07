using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyCaseReactModel
    {
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel CourtState { get; set; } = new KeyAndDescriptionReactModel(State.Texas);
        [TsNotNull, NotNull]
        public string CourtDistrict { get; set; } = "";
        [TsNotNull, NotNull]
        public string CourtDivision { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel AssetType { get; set; } = new KeyAndDescriptionReactModel(Domain.NamedConstants.AssetType.GetDefault());
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ChapterType { get; set; } = new KeyAndDescriptionReactModel(Domain.NamedConstants.ChapterType.Chapter11);
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Status { get; set; } = new KeyAndDescriptionReactModel(BankruptcyStatusType.GetDefault());
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel SigningAttorney { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string CaseNumber { get; set; } = "";
        [TsNotNull, NotNull]
        public string ChapterConversionDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string DateFiled { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string StatusDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string CaseAlert { get; set; } = "";
        [TsNotNull, NotNull]
        public string Judge { get; set; } = "";
        [TsNotNull, NotNull]
        public AlertMessage SuitsLastChecked { get; set; } = new AlertMessage();
        [TsNotNull, NotNull]
        public AlertMessage TaxesLastChecked { get; set; } = new AlertMessage();
        [TsNotNull, NotNull]
        public TotalAmountClaimedReactModel TotalAmountClaimed { get; set; } = new TotalAmountClaimedReactModel();
    }
}