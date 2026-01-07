namespace SuitSystem.Core.Web.Models.JSON
{

    public class DashboardModel : IHaveAlert
    {
        public string AccumailExpirationDate { get; set; }
        public bool CanEFile { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}