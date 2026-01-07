using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions
{

    public interface IHaveCauseListAfterActionFields
    {
        [NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Case")]
        IList<CauseListItemUpdateModel> Items { get; }
    }
}