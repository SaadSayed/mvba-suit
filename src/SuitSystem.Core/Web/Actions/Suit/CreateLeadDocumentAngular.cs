using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateLeadDocumentAngular : RequestHandler<CreateLeadDocumentAngular.Request, SessionModel>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [DebuggerStepThrough]
        public CreateLeadDocumentAngular(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        private SessionModel SaveToSession(IHaveCreateLeadDocumentInfo model)
        {
            var key = $"EFileUpload_Lead_{_mediator.CurrentUser().LoginName}_{_systemService.CurrentDateTime.DisplayAs_19760923_UNDERSCORE_211532()}";
            _mediator.Send(new AddEntryToSession.Request(key, model)).Wait();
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

            if (request.FilingAttorney.SelectedValue?.Id == 0)
            {
                return new SessionModel
                {
                    Alert = Alert.Failure("Please select a signing attorney.")
                };
            }

            if (request.LegalDocument.SelectedValue?.Id == 0)
            {
                return new SessionModel
                {
                    Alert = Alert.Failure(EFilingService.DocumentTypeCannotBeEmptyPleaseSelectADocumentTypeAndTryAgainMessage)
                };
            }

            if (request.OptionalServices.Where(x => x.Selected).Any(x => x.HasMultiplier && !x.Multiplier.HasValue))
            {
                var missingMultipliers = request.OptionalServices.Where(x => x.Selected).Where(x => x.HasMultiplier && !x.Multiplier.HasValue).Select(x => x.Name).ToList().CombineAsEnglishSentence();
                return new SessionModel
                {
                    Alert = Alert.Failure("Error uploading the file. Additional Service" + (missingMultipliers.Length > 1 ? "s" : "") + " " + missingMultipliers + " must have a multiplier value.")
                };
            }
            if (request.OptionalServices.Where(x => !x.Selected).Any(x => x.IsRequired))
            {
                var missingRequired = request.OptionalServices.Where(x => !x.Selected).Where(x => x.IsRequired).Select(x => x.Name).ToList().CombineAsEnglishSentence();
                return new SessionModel
                {
                    Alert = Alert.Failure("Error uploading the file. Additional Service" + (missingRequired.Length > 1 ? "s" : "") + " " + missingRequired + " is required by the court.")
                };
            }
            return SaveToSession(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SessionModel>, IHaveCreateLeadDocumentInfo
        {
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId LegalDocument { get; set; } = new DropDownListModel();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId FilingAttorney { get; set; } = new DropDownListModel();
            [TsNotNull]
            public IList<SimpleEFileTexasCodeModel> OptionalServices { get; set; } = new List<SimpleEFileTexasCodeModel>();
            [TsNull]
            public string Description { get; set; }
            [TsNull]
            public string Comments { get; set; }
            [TsNotNull]
            public string CaseId { get; set; } = "";
            [TsNull]
            public string CourtCode { get; set; }
            public int EnvelopeId { get; set; }
        }
    }

    public interface IHaveCreateLeadDocumentInfo
    {
        [NotNull, ValidationType(typeof(LegalDocument))]
        DropDownListRequestModelHavingSelectedValueWithId LegalDocument { get; set; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithId FilingAttorney { get; set; }
        [NotNull]
        IList<SimpleEFileTexasCodeModel> OptionalServices { get; set; }
        [CanBeNull]
        string Description { get; set; }
        [CanBeNull]
        string Comments { get; set; }
        [NotNull, ValidationType(typeof(Case))]
        string CaseId { get; set; }
        [CanBeNull]
        string CourtCode { get; set; }
        int EnvelopeId { get; set; }
    }
}