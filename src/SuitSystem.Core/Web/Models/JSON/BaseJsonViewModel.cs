using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class BaseJsonViewModel : IHaveAlert
    {
        public string Key { get; set; }
        [TsNotNull]
        public Alert Alert { get; set; } = Alert.Success("");
    }
}