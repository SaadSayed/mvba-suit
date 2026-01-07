namespace SuitSystem.Core.Web.Models.JSON
{
    public class FooterAngularModel : IHaveAlert
    {
        public string BuildInfo { get; set; }
        public string CompanyName { get; set; }
        public string CopyrightYear { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}