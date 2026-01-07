using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Models
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveUserMenuInfo
    {
        PermissionModel CurrentUserPermissions { get; set; }
        List<BatchListItemModel> CurrentUserBatches { get; set; }
        List<WorkingSet> CurrentUserWorkingSetsOrderedByDisplayOrderNumber { get; set; }
    }
}