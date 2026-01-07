using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class BankruptcyAttorneyAngularModel : IHaveMessage, IHaveAlert
    {
        public DropDownListModel CommonBankruptcyAttorney { get; set; } = new DropDownListModel();
        public BankruptcyAttorneyContactAngularModel ContactDetails { get; set; } = new BankruptcyAttorneyContactAngularModel();
        public string Id { get; set; }
        public bool IsProSe { get; set; }
        public List<KeyValue> Participants { get; set; } = new List<KeyValue>();
        public SemanticDropDownListModel ServiceType { get; set; } = new SemanticDropDownListModel();
        public SemanticRadioButtonListModel Status { get; set; } = new SemanticRadioButtonListModel();
        public int BankruptcyCaseId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }

    [ExportTsInterface, TsIgnoreBase]
    public class BankruptcyAttorneyReactModel
    {
        [TsNotNull, NotNull]
        public BankruptcyAttorneyContactReactModel ContactDetails { get; set; } = new BankruptcyAttorneyContactReactModel();
        [TsNotNull, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Id { get; set; } = null;
        public bool IsProSe { get; set; }
        [TsNotNull, NotNull]
        public IList<string> LinkedParticipants { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ServiceType { get; set; } = new KeyAndDescriptionReactModel(BankruptcyServiceType.GetDefault());
        [TsNotNull, NotNull]
        public string BankruptcyCaseId { get; set; } = "";
        public bool Inactive { get; set; }
    }
}