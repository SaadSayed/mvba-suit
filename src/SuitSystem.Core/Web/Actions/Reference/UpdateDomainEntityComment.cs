using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateDomainEntityComment : RequestHandler<UpdateDomainEntityComment.Request, ReactResponseModel<DomainEntityCommentReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateDomainEntityComment(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<DomainEntityCommentReactModel> Update(IHavePopulateDomainEntityCommentFields request, RavenDomainEntityComment existingComment)
        {

            var result = _mediator.Send(new CreateDomainEntityComment.Request
            {
                ClientContext = existingComment.ClientContext.ToList(),
                DomainId = existingComment.DomainId,
                Text = request.Text,
                Type = request.Type,
                Version = request.Version,
                UpdateId = existingComment.ControlNumber
            }).Result;
            if (result.Alert.IsSuccess())
            {
                // mark the existing one as updated -- content is add no edit
                existingComment.Status = DomainEntityCommentStatusType.Updated.Key;

                // ReSharper disable once PossibleNullReferenceException
                existingComment.UpdatedDate = result.Item.CreatedDate.GetDate();
                existingComment.UpdatedBy = result.Item.CreatedBy.Key;
                _ravenDbSaveService.Save(existingComment);

                result.Alert = Alert.Success($"{typeof(RavenDomainEntityComment).GetUiDescription()} updated.");
            }
            return result;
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
                return new ReactResponseModel<DomainEntityCommentReactModel> { Alert = Alert.Failure($"Cannot update a {typeof(RavenDomainEntityComment).GetUiDescription()} that has been {comment.Status}.") };
            }

            return Update(request, comment);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<DomainEntityCommentReactModel>>, IHavePopulateDomainEntityCommentFields
        {
            [TsNotNull]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Text { get; set; } = "";
            [TsNotNull]
            public string Type { get; set; } = "";
            [TsNotNull]
            public string Version { get; set; } = "";
        }
    }
}