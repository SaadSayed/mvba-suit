namespace SuitSystem.Core.Web.Models.JSON
{
    public class SavedModelWithNaturalKey : IHaveAlert
    {
        public SavedModelWithNaturalKey(string id, Alert alert)
        {
            Id = id;
            Alert = alert;
        }

        public SavedModelWithNaturalKey()
        {
        }

        public string Id { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}