namespace SuitSystem.Core.Web.Models.JSON
{

    public class SavedModelWithStringId : IHaveAlert, IUseKeyToEdit
    {
        public SavedModelWithStringId(string id, Alert alert)
        {
            Id = id;
            Alert = alert;
        }

        public SavedModelWithStringId()
        {
        }

        public string Id { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public string Key { get; set; }
        public bool UseKeyToEdit { get; set; }
    }
}