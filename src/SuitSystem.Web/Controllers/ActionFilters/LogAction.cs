using SuitSystem.Core;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class LogAction
    {
        public string ActionDate { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string LoginName { get; set; }
        public object Model { get; set; }
        public string ModelJson { get; set; }
        public string ModelType { get; set; }
        public object ResultModel { get; set; }
        public object OtherInfo { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}