using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Models
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IUserPermissionsMap
    {
        PermissionModel Permission { get; set; }
    }
}