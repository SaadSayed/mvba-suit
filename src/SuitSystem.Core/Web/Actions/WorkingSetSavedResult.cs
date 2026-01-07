using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [ExportTsInterface]
    public class WorkingSetSavedResult : ListItem, IHaveAlert
    {
        public Alert Alert { get; set; } = Alert.Success("");
    }
}