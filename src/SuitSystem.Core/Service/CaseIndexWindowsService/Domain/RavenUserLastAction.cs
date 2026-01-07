using System.Linq;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [DomainEntityUIDescription("user last action")]
    [RavenDbCollectionName("UserLastAction")]
    public class RavenUserLastAction : IHaveStringId
    {
        public string UserKey { get; set; }
        public string LastAction { get; set; }
        public string Id => UserKey.ToFullyQualifiedRavenDbId<RavenUserLastAction>();

        public bool MatchesOneOf(params string[] controllerActionLastActionMessages)
        {
            return controllerActionLastActionMessages.Any(x=> LastAction.StartsWith(x));
        }
    }
}