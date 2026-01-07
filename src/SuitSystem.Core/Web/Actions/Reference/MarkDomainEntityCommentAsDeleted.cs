using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class MarkDomainEntityCommentAsDeleted : RequestHandler<MarkDomainEntityCommentAsDeleted.Request, ReactResponseModel<DomainEntityCommentReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkDomainEntityCommentAsDeleted(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<DomainEntityCommentReactModel> Update(RavenDomainEntityComment existingComment)
        {
            // mark the existing one as updated -- content is add no edit
            existingComment.Status = DomainEntityCommentStatusType.Deleted.Key;

            // ReSharper disable once PossibleNullReferenceException
            existingComment.DeletedDate = _mediator.CurrentDateTime();
            existingComment.DeletedBy = _mediator.CurrentUser().Key;
            _ravenDbSaveService.Save(existingComment);

            var userCache = _mediator.CreateUserCache();
            var model = _mediator.Send(new ConvertToDomainEntityCommentReactModel.Request(existingComment, userCache)).Result;
            return new ReactResponseModel<DomainEntityCommentReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<DomainEntityCommentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<DomainEntityCommentReactModel>(null, alert);
            }
            var comment = _ravenDbRepository.Get<RavenDomainEntityComment>(request.Id);
            if (comment is null)
            {
                return new ReactResponseModel<DomainEntityCommentReactModel> { Alert = Alert.GetIdInvalidForTypeAlert<RavenDomainEntityComment>(request.Id) };
            }

            if (comment.Status != DomainEntityCommentStatusType.Active.Key)
            {
                return new ReactResponseModel<DomainEntityCommentReactModel> { Alert = Alert.Failure("Cannot delete a comment that has been "+ comment.Status +".") };
            }

            return Update(comment);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<DomainEntityCommentReactModel>>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, ValidationRequireNonEmpty]
            public string Id { get; }
        }
    }
}