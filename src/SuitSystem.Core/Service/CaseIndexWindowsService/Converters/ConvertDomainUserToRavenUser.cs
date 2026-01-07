using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainUserToRavenUser : RequestHandler<ConvertDomainUserToRavenUser.Request, RavenUser>
    {

        private static RavenUser Convert(User user)
        {
            return new RavenUser
            {
                UserId = user.Id,
                DisplayName = user.DisplayName,
                Key = user.Key,
                Active = user.Active,
                Alias = user.Alias,
                HasFieldsNeededToFileCase = user.HasFieldsNeededToFileCase,
                Email = user.Email,
                LoginName = user.LoginName
            };
        }
        
        protected override RavenUser Handle(Request request)
        {
            return Convert(request.User);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenUser>
        {
            public User User { get; }

            public Request(User user)
            {
                User = user;
            }
        }
    }
}