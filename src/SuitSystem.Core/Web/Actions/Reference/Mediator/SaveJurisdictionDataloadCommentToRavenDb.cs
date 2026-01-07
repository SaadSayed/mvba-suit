using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveJurisdictionDataloadCommentToRavenDb : RequestHandler<SaveJurisdictionDataloadCommentToRavenDb.Request, Notification>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveJurisdictionDataloadCommentToRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        protected override Notification Handle(Request request)
        {
            var JurisdictionDataloadComment = request.JurisdictionDataloadComment;
            _ravenDbSaveService.Save(JurisdictionDataloadComment);
            return Notification.Empty;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(JurisdictionDataloadComment jurisdictionDataloadComment)
            {
                JurisdictionDataloadComment = jurisdictionDataloadComment;
            }

            public JurisdictionDataloadComment JurisdictionDataloadComment { get; }
        }
    }
}