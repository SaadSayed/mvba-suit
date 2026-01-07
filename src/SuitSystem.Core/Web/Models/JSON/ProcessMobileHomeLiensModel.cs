namespace SuitSystem.Core.Web.Models.JSON
{

    public class ProcessMobileHomeLiensModel : IHaveAlert
    {
        public Alert Alert { get; set; } = Alert.Success("");
    }
}