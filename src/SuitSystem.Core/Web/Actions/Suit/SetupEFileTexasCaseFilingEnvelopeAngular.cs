using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupEFileTexasCaseFilingEnvelopeAngular : RequestHandler<SetupEFileTexasCaseFilingEnvelopeAngular.Request, EFilingEnvelopeModel2>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string NoAttorneyMessage = "Could not map a signing attorney for this case. Are there multiple assigned to Jurisdictions for the Plaintiffs/Intervenors?";
        public const string AttorneyNotMappedMessage = "Signing attorney has not been mapped (eFiling Id on Attorney reference page). Please contact admin to have the attorney mapped.";
        public const string NoDefendantsMessage = "Cases with no defendants cannot be filed";
        private const string EFilingNotEnabledMessage = "eFiling has not been enabled for this County/StateCourt.";
        private const string NoEFilingDocumentsConfigured = "No eFiling documents have been configured for this County/StateCourt.";
        private const string UserEFileTexasPasswordNotConfiguredMessage = "Your eFiling email and password must be configured in the system before you can e-File.";
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupEFileTexasCaseFilingEnvelopeAngular(
            IMediator mediator,
            IDropDownListValueService dropDownListValueService,
            IValidationService validationService)
        {
            _mediator = mediator;
            _dropDownListValueService = dropDownListValueService;
            _validationService = validationService;
        }

        private EFilingEnvelopeModel2 Convert(Case @case)
        {
            var filingCourt = _mediator.Send(new GetEFileTexasFilingCourt.Request(@case)).Result;
            var user = _mediator.CurrentUser();
            var isEFilingEnabled = _mediator.Send(new IsEFilingEnabled.Request(@case)).Result;

            // ReSharper disable UseObjectOrCollectionInitializer
            var model = new EFilingEnvelopeModel2();
            model.CaseId = @case.Id;
            model.CauseNumber = @case.CauseNumber;
            model.ControlNumber = @case.ControlNumber;
            model.CaseDetails = @case.GetCaseDetails();
            model.IsSubsequentFiling = !@case.IsInitialFiling;
            model.UserCanSubmitFilings = user.HasFieldsNeededToFileCase;
            model.HasAttorney = !(@case.SigningAttorney is null);
            model.IsAttorneyMapped = @case.SigningAttorney?.CanFileCases ?? false;
            model.HasDefendants = @case.Defendants.Any();
            model.IsEFilingEnabled = isEFilingEnabled.Item1;
            model.HasLegalDocumentsConfigured = _mediator.Send(new GetValidLegalDocuments.Request(@case, ConvertCaseToCivilCaseFiling.StandAloneDocumentCode)).Result.Any();
            model.IsCourtValid = filingCourt.Item2.IsValid || 
                                 filingCourt.Item2.ErrorsAndWarnings == EFileTexasCachedInfoCommon.YouMayStillFileMessage;
            // ReSharper restore UseObjectOrCollectionInitializer

            if (model.IsCourtValid && !(filingCourt.Item1 is null))
            {
                model.CourtCode = filingCourt.Item1.Code;
            }

            model.MaximumEnvelopeSize = _mediator.GetApplicationConfigurationSetting("EFileTexas.EnvelopeSize").ToDecimal();
            model.MaximumFileSize = _mediator.GetApplicationConfigurationSetting("SuitSystem.UploadFileMaxSize").ToDecimal();
            model.EnvelopeSize = 0;
            model.MaximumFileSizeInMB = DisplaySizeInMB(model.MaximumFileSize);
            model.EnvelopeSizeInMB = DisplaySizeInMB(model.EnvelopeSize);
            model.RemainingEnvelopeSize = model.MaximumEnvelopeSize - model.EnvelopeSize;
            model.RemainingEnvelopeSizeInMB = DisplaySizeInMB(model.RemainingEnvelopeSize);
            model.CanAddEditCaseFiling = model.IsEFilingEnabled && model.IsAttorneyMapped && model.HasDefendants;
            model.CanSelectServiceType = _mediator.CurrentUserPermissions().IsAdmin;
            model.ServiceType = _mediator.Send(new GetEFilingServiceTypesRadioButtonList.Request(EFileTexasEnvelopeServiceType.FileAndServe)).Result;

            var signingAttorney = @case.SigningAttorney;
            var envelopeLevelCommentsConfiguration = _mediator.Send(new GetCourtEnvelopeLevelCommentConfiguration.Request(filingCourt.Item1?.Code)).Result;

            model.NewEFiling = new NewEFilingModel
            {
                LegalDocument = new DropDownListModel
                {
                    Values = GetLegalDocuments(@case)
                },
                FilingAttorney = new DropDownListModel
                {
                    Values = _dropDownListValueService.GetActiveAttorneysAndCaseAttorneyOrderedByName(signingAttorney).Where(x => !string.IsNullOrEmpty(x.EFileTexasGuid)).Select(x => new KeyValue(x.Id, x.Name)).ToList()
                },
                CaseId = @case.Id.ToString(),
                CourtCode = filingCourt.Item1?.Code ?? @case.FilingCourt?.EFileTexasCourt(@case.FilingCounty)?.Code, // falls back to the user provided court when we're filing into an existing case that we didn't create
                CommentsNotAllowed = envelopeLevelCommentsConfiguration.Item1 == OptionalRequiredNotAllowed.NotAllowed,
                CommentsRequired = envelopeLevelCommentsConfiguration.Item1 == OptionalRequiredNotAllowed.Required
            };
            if (!(signingAttorney is null))
            {
                model.NewEFiling.FilingAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
            }

            var validations = _validationService.For<NewEFilingModel>().GetValidations(model.NewEFiling);
            model.NewEFiling.Validation = new ValidationModel(validations);

            if (!model.PreventSubmit)
            {
                model.PreventSubmit = !(_mediator.Send(new CanSubmitFiling.Request(@case)).Result.Item1 &&
                                        user.HasFieldsNeededToFileCase);
            }

            model.Alert = VerifyEFileTexasValidity(model, isEFilingEnabled, filingCourt, true);
            return model;
        }

        private List<KeyValue> GetLegalDocuments(Case @case, string eFileTexasDocumentTypeCode = null)
        {
            var legalDocuments = _mediator.Send(new GetValidLegalDocuments.Request(@case, eFileTexasDocumentTypeCode ?? ConvertCaseToCivilCaseFiling.StandAloneDocumentCode)).Result;

            return legalDocuments
                .Select(x =>
                {
                    var hasDocumentCode = true;
                    try
                    {
                        ConvertCaseToCivilCaseFiling.GetDocumentFilingCode(@case, x);
                    }
                    catch
                    {
                        hasDocumentCode = false;
                    }

                    return new
                    {
                        x.Id,
                        x.Name,
                        Inactive = (!hasDocumentCode).ToString()
                    };
                })
                .Where(x => x.Inactive != true.ToString())
                .OrderBy(x => x.Name)
                .Select(x => new KeyValue(x.Id, x.Id.ToString(), x.Name)).ToList();
        }

        private static decimal ConvertToMB(decimal sizeInBytes)
        {
            return sizeInBytes / 1024 / 1024;
        }

        private static string DisplaySizeInMB(decimal sizeInBytes)
        {
            return $"{ConvertToMB(sizeInBytes).FormatAsTwoDigitDecimalValue()} MB";
        }

        // ReSharper disable SuggestBaseTypeForParameter
        private static Alert VerifyEFileTexasValidity(EFilingEnvelopeModel2 model, Tuple<bool, Notification> isEFilingEnabled, Tuple<EFileTexasConfiguration, Notification> filingCourt, bool checkUserPermissionToSubmitFilings)
            // ReSharper restore SuggestBaseTypeForParameter
        {
            var errorMessages = new List<string>();
            var warningMessages = new List<string>();
            if (checkUserPermissionToSubmitFilings && !model.UserCanSubmitFilings)
            {
                warningMessages.Add(UserEFileTexasPasswordNotConfiguredMessage);
            }

            if (!model.HasDefendants)
            {
                errorMessages.Add(NoDefendantsMessage);
            }

            if (!model.HasAttorney)
            {
                errorMessages.Add(NoAttorneyMessage);
            }

            if (!model.IsAttorneyMapped)
            {
                errorMessages.Add(AttorneyNotMappedMessage);
            }

            if (!isEFilingEnabled.Item2.IsValid)
            {
                errorMessages.Add(EFilingNotEnabledMessage + (!isEFilingEnabled.Item2.IsValid ? " - " + isEFilingEnabled : ""));
            }

            if (!model.HasLegalDocumentsConfigured)
            {
                errorMessages.Add(NoEFilingDocumentsConfigured);
            }

            if (!filingCourt.Item2.IsValid)
            {
                if (filingCourt.Item2.HasErrors)
                {
                    errorMessages.Add(filingCourt.Item2.Errors);
                }

                if (filingCourt.Item2.HasWarnings)
                {
                    warningMessages.Add(filingCourt.Item2.Warnings);
                }
            }

            return errorMessages.Any()
                ? Alert.Failure(errorMessages.Concat(warningMessages).Join("\n"))
                : warningMessages.Any()
                    ? Alert.Warning(warningMessages.Join("\n"))
                    : Alert.Empty();
        }

        protected override EFilingEnvelopeModel2 Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFilingEnvelopeModel2
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Convert(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingEnvelopeModel2>
        {
            public Request(string caseIdOrKey)
            {
                CaseIdOrKey = caseIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
        }
    }
}