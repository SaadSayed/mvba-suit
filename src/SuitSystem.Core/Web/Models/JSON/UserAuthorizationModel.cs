using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class UserAuthorizationModel : IHaveAlert
    {
        public int UserId { get; set; }
        public string LoginName { get; set; }
        public PermissionModel Permission { get; set; } = new PermissionModel();
        public bool IsTestServer { get; set; }
        public bool MinifyFiles { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}