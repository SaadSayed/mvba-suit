using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyDocumentGenerationAngularModel : IHaveValidation, IHaveAlert
    {
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public DateTime SignDate { get; set; }
        public string TaxYears { get; set; }
        public string CheckNumber { get; set; }
        public string ClaimClass { get; set; }
        public decimal CheckAmount { get; set; }
        [RequiresNonNullValueForPersistence]
        public DropDownListModel SigningAttorney { get; set; } = new DropDownListModel();
        public string SecondaryAttorney { get; set; }
        public List<KeyValue> PotentialClaimants { get; set; } = new List<KeyValue>();
        public List<KeyValue> Claimants { get; set; } = new List<KeyValue>();
        public List<KeyValue> ClaimantTracts { get; set; } = new List<KeyValue>();
        public DropDownListModel TaxCalculationMonth { get; set; } = new DropDownListModel();
        public int TaxCalculationYear { get; set; }
        public string PlanTitle { get; set; }
        public bool IsAmendedProofOfClaim { get; set; }
        public List<string> ClaimTypes { get; set; } = new List<string>();
        public bool HasSignDate { get; set; }
        public bool HasSigningAttorney { get; set; }
        public bool HasTaxCalculationMonthAndYear { get; set; }
        public bool HasCheckDetails { get; set; }
        public bool HasSelectedClaimantTracts { get; set; }
        public bool HasTaxYears { get; set; }
        public bool HasClaimants { get; set; }
        public bool HasPotentialClaimants { get; set; }
        public bool HasOptionToAmendProofOfClaim { get; set; }
        public bool HasClaimClass { get; set; }
        public bool HasPlanTitle { get; set; }
        public bool HasOptionToIncludeAdequateProtectionLanguage { get; set; }
        public bool IncludeAdequateProtectionLanguage { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}