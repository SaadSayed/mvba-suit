using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models
{

    public class AccountIdToHoldKey : IAmValidatable
    {
        [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
        public string EnterprisePropertyAccountId { get; set; } = "";
        [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
        public string HoldKey { get; set; } = "";
    }
}