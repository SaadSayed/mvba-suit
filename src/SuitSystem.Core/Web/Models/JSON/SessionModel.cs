using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface, TsIgnoreBase]
    public class SessionModel : IHaveAlert
    {
        public SessionModel(string key)
        {
            Key = key;
        }

        public SessionModel()
        {
        }

        public string Key { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
    }
}