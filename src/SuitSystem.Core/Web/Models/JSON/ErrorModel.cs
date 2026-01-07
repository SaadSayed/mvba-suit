namespace SuitSystem.Core.Web.Models.JSON
{

    public class ErrorModel : IHaveAlert
    {
        public Alert Alert { get; set; } = Alert.Success("");
    }
}