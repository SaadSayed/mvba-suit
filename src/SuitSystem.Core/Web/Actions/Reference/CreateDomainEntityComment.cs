using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateDomainEntityComment : RequestHandler<CreateDomainEntityComment.Request, ReactResponseModel<DomainEntityCommentReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateDomainEntityComment(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<DomainEntityCommentReactModel> Save(Request request)
        {
            var comment = new RavenDomainEntityComment();

            var populateAlert = _mediator.Send(new PopulateRavenDomainEntityComment.Request(request, comment)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<DomainEntityCommentReactModel>(null, populateAlert);
            }

            comment.ControlNumber = GetNewId();
            comment.ClientContext = request.ClientContext;
            comment.DomainId = request.DomainId;
            comment.CreateDate = _mediator.CurrentDate();
            comment.CreatedBy = _mediator.CurrentUser().Key;
            comment.Status = DomainEntityCommentStatusType.Active.Key;
            comment.UpdateId = request.UpdateId;

            _ravenDbSaveService.Save(comment);
            var userCache = _mediator.CreateUserCache();

            var model = _mediator.Send(new ConvertToDomainEntityCommentReactModel.Request(comment, userCache)).Result;
            var response = new ReactResponseModel<DomainEntityCommentReactModel>(model, Alert.Success($"{typeof(RavenDomainEntityComment).GetUiDescription()} was created."));
            return response;
        }

        private string GetNewId()
        {
            var controlNumber = GetNewControlNumber.CreateRandomControlNumber();
            while (!(_ravenDbRepository.Get<RavenDomainEntityComment>(controlNumber) is null))
            {
                controlNumber = GetNewControlNumber.CreateRandomControlNumber();
            }
            return controlNumber;
        }

        protected override ReactResponseModel<DomainEntityCommentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<DomainEntityCommentReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<DomainEntityCommentReactModel>>, IHavePopulateDomainEntityCommentFields
        {
            [TsNotNull]
            public string DomainId { get; set; } = "";
            [TsNotNull]
            public IList<KeyAndDescription> ClientContext { get; set; } = new List<KeyAndDescription>();
            [TsNotNull]
            public string Text { get; set; } = "";
            [TsNotNull]
            public string Type { get; set; } = "";
            [TsNotNull]
            public string Version { get; set; } = "";
            [TsIgnore, ValidationReplaceEmptyStringWithNull, CanBeNull, TsNull]
            public string UpdateId { get; set; }
        }
    }
}