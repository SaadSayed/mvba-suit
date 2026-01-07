using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetDomainEntityComment : RequestHandler<GetDomainEntityComment.Request, ReactResponseModel<DomainEntityCommentReactModel>>
    {
        private readonly IMediator _mediator;

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDomainEntityComment(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<DomainEntityCommentReactModel> Get(RavenDomainEntityComment comment)
        {
            var userCache = _mediator.CreateUserCache();
            var letterTemplateModel = _mediator.Send(new ConvertToDomainEntityCommentReactModel.Request(comment, userCache)).Result;
            return new ReactResponseModel<DomainEntityCommentReactModel>
            {
                Item = letterTemplateModel
            };
        }

        protected override ReactResponseModel<DomainEntityCommentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<DomainEntityCommentReactModel>(null, alert);
            }
            var comment = _ravenDbRepository.Get<RavenDomainEntityComment>(request.CommentId);
            if (comment is null)
            {
                return new ReactResponseModel<DomainEntityCommentReactModel> { Alert = Alert.GetIdInvalidForTypeAlert<RavenDomainEntityComment>(request.CommentId) };
            }
            return Get(comment);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<DomainEntityCommentReactModel>>
        {
            public Request(string commentId)
            {
                CommentId = commentId;
            }

            [TsNotNull, NotNull]
            public string CommentId { get; }
        }
    }
}