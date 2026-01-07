using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateNonLeadDocumentAngular : RequestHandler<CreateNonLeadDocumentAngular.Request, SessionModel>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [DebuggerStepThrough]
        public CreateNonLeadDocumentAngular(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        private SessionModel StoreToSession(IHaveAttachmentFields request)
        {
            var key = $"EFileUpload_NonLead_{_mediator.CurrentUser().LoginName}_{_systemService.CurrentDateTime.DisplayAs_19760923_UNDERSCORE_211532()}";
            _mediator.Send(new AddEntryToSession.Request(key, request)).Wait();
            var sessionModel = new SessionModel(key)
            {
                Alert = Alert.Success("Saved file details")
            };
            return sessionModel;
        }

        protected override SessionModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SessionModel
                {
                    Alert = alert
                };
            }

            if (request.DocumentType.SelectedValue?.Key is null || string.IsNullOrEmpty(request.DocumentType.SelectedValue.Key))
            {
                return new SessionModel
                {
                    Alert = Alert.Failure("Please select a document type.")
                };
            }

            return StoreToSession(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SessionModel>, IHaveAttachmentFields
        {
            [TsNotNull]
            public string FilingId { get; set; } = "";
            [TsNotNull]
            public string CaseId { get; set; } = "";
            [TsNull]
            public string EFileTexasDocumentType { get; set; }
            [TsNull] // ??
            public string Description { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey DocumentType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull] // ??
            public string FilingComponentCode { get; set; }
        }
    }

    public interface IHaveAttachmentFields
    {
        [NotNull, ValidationType(typeof(EFileTexasDocumentFiling))]
        string FilingId { get; set; }
        [NotNull, ValidationType(typeof(Case))]
        string CaseId { get; set; }
        [CanBeNull, ValidationType(typeof(EFileTexasDocumentType))]
        string EFileTexasDocumentType { get; set; }
        [CanBeNull] // ??
        string Description { get; set; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithKey DocumentType { get; set; }
        [CanBeNull] // ??
        string FilingComponentCode { get; set; }
    }
}