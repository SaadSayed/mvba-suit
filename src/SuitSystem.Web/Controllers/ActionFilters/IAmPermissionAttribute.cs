namespace SuitSystem.Web.Controllers.ActionFilters
{
    /// <summary>
    /// used by unit tests
    /// </summary>
    public interface IAmPermissionAttribute
    {
        void GrantPermissionToCurrentUser();
        void DenyPermissionToCurrentUser();

        string GetPermissionNameForJavaScript();
    }
}