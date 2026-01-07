using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyCaseViewModel : IHaveAlert, IHaveValidation
    {
        public string Asset { get; set; }
        public string ChapterType { get; set; }
        public string Status { get; set; }
        public string SigningAttorney { get; set; }

        public IList<BankruptcyEntityModel> OtherBusinessNames { get; set; } = new List<BankruptcyEntityModel>();
        public IList<BankruptcyEntityModel> Attorneys { get; set; } = new List<BankruptcyEntityModel>();
        public IList<BankruptcyEntityModel> ActiveClaimants { get; set; } = new List<BankruptcyEntityModel>();
        public IList<BankruptcyEntityModel> InactiveClaimants { get; set; } = new List<BankruptcyEntityModel>();
        public string CaseNumber { get; set; }
        public DateTime? DateFiled { get; set; }
        [NotNull]
        public string Id { get; set; } = "";
        public DateTime? StatusDate { get; set; }
        public string CaseAlert { get; set; }
        public string Court { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool HasSuits { get; set; }
        public bool CanMergeTracts { get; set; }
        public bool CanUpdateTaxes { get; set; }
        public AlertMessage SuitsLastChecked { get; set; } = new AlertMessage();
        public AlertMessage TaxesLastChecked { get; set; } = new AlertMessage();
        public string ClaimantJurisdiction { get; set; }
        public IList<BankruptcyCaseParticipantViewModel> Debtors { get; set; } = new List<BankruptcyCaseParticipantViewModel>();
        public IList<BankruptcyCaseParticipantViewModel> Trustees { get; set; } = new List<BankruptcyCaseParticipantViewModel>();
        public IList<BankruptcyCaseParticipantViewModel> UsTrustees { get; set; } = new List<BankruptcyCaseParticipantViewModel>();
        public IList<BankruptcyCaseParticipantViewModel> OtherParticipants { get; set; } = new List<BankruptcyCaseParticipantViewModel>();
        public bool HasTrustee { get; set; }
        public bool HasUSTrustee { get; set; }
        public IList<BankruptcyEntityModel> PotentialClaimants { get; set; } = new List<BankruptcyEntityModel>();
        public bool HasClaimAmount { get; set; }
        public string TotalAmountClaimed { get; set; }
        public IList<BankruptcyTractDetailModel> ActiveTracts { get; set; } = new List<BankruptcyTractDetailModel>();
        public IList<BankruptcyTractDetailModel> InactiveTracts { get; set; } = new List<BankruptcyTractDetailModel>();
        public string DebtorSearchTerms { get; set; }
        public IList<KeyValue> Suits { get; set; } = new List<KeyValue>();
        public bool ShouldSearchSuits { get; set; }
        public bool HasFiles { get; set; }
        public string EntityType { get; set; }
        public string Judge { get; set; }
        public EntitySortModel TractOrder { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}