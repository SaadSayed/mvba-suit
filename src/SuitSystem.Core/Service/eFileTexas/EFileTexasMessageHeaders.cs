using TexasCourtFiling.Domain.eFileTexas.Messages;

namespace SuitSystem.Core.Service.eFileTexas
{
    public class EFileTexasMessageHeaders : IHaveWebRequestInfo
    {
        public string TylApiAuth { get; set; }
        public string TylApiTenant { get; set; }
        public string UsLegalProBaseUrl { get; set; }
        public string UsLegalProClientToken { get; set; }
        public IHaveUserCredentials UserCredentials { get; set; }
        public string MvbaNfrcUrl { get; set; }
        public bool IgnoreCache { get; set; }
    }
}