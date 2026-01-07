using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LawOfficerAngularModel : IHaveValidation, IHaveMessage, IHaveAlert
    {
        public AngularUsAddressModel Address { get; set; } = new AngularUsAddressModel();
        public string Comment { get; set; }
        public string ContactName { get; set; }
        public DropDownListModel County { get; set; } = new DropDownListModel();
        public IList<KeyValue> CourtesyTitleTypes { get; set; }
        public string DeputyName { get; set; }
        public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
        public string Id { get; set; }
        public SemanticDropDownListModel LawOfficerType { get; set; } = new SemanticDropDownListModel();
        public string Name { get; set; }
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        [CanBeNull]
        public string PrecinctNumber { get; set; }
        public string DateLastUpdated { get; set; }
        public bool IsServiceOfficer { get; set; }
        public string LastUpdatedBy { get; set; }
        public bool CanDownloadLabel { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}