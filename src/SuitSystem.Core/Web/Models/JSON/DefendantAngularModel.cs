using System.Collections.Generic;

using SuitSystem.Core.Common;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DefendantAngularModel : NavigationAngularModel, IHaveMessage, IHaveAlert, IHaveValidation
    {
        public string Alias { get; set; }
        public string AmountsDue { get; set; }
        public bool AnswerType { get; set; }
        public List<AnswerListItemModel> Answers { get; set; } = new List<AnswerListItemModel>();
        public SemanticDropDownListModel BusinessIncorporationState { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel BusinessStatus { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel Capacity { get; set; } = new SemanticDropDownListModel();
        public string CaseDetails { get; set; }
        public int CaseId { get; set; }
        public string CaseNumber { get; set; }
        public List<CitationListItemModel> CitationHistory { get; set; } = new List<CitationListItemModel>();
        public List<EventListItemAngularModel> CommentHistory { get; set; } = new List<EventListItemAngularModel>();
        public DropDownListModel CommonDefendant { get; set; } = new DropDownListModel();
        public DropDownListModel CommonServiceParty { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel DefendantType { get; set; } = new SemanticDropDownListModel();
        public int DisplayOrderNumber { get; set; }
        public string GivenName { get; set; }
        public int Id { get; set; }
        public string Information { get; set; }
        public string LienReference { get; set; }
        public AngularUsAddressModel MailingAddress { get; set; } = new AngularUsAddressModel();
        public string MiddleName { get; set; }
        public string Name { get; set; }
        public string NameSuffix { get; set; }
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        public SemanticDropDownListModel SecretaryOfStateType { get; set; } = new SemanticDropDownListModel();
        public AngularUsAddressModel ServiceAddress { get; set; } = new AngularUsAddressModel();
        public string ServiceParty { get; set; }
        public SemanticDropDownListModel ServicePartyType { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel ServiceType { get; set; } = new SemanticDropDownListModel();
        public string SpecialInstructions { get; set; }
        public string Surname { get; set; }
        public List<KeyValue> DefendantTracts { get; set; } = new List<KeyValue>();
        public DefendantRules Rules { get; set; } = new DefendantRules();

        public string HasNoTractsMessage { get; set; }
        public string LastAnswer { get; set; }
        public string LastCitation { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool HasSpecialInstructions { get; set; }
        public bool IsCaseDeactivated { get; set; }
        public bool HasMailingAddress { get; set; }
        /// <summary>
        ///  placeholder for DismissCaseDefendantsModel.SelectedDefendantIds
        /// </summary>
        public int[] SelectedDefendantIds { get; set; }
        public string ServiceEmail { get; set; }
        public string CaseControlNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}