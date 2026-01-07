using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountHoldModel
    {
        public bool ApplyToAllAccountsForThisOwner { get; set; }
        public UserAngularModel CreatedBy { get; set; }
        public int Id { get; set; }
        public DateTime? HoldDate { get; set; }
        public string HoldName { get; set; }
        public string HoldKey { get; set; }
        public int Priority { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
    }

    public class PropertyAccountHoldComponentModel : IAmValidatable // variation of the above
    {
        [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
        public string HoldDate { get; set; } = "";
        [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
        public string HoldKey { get; set; } = "";
    }
}