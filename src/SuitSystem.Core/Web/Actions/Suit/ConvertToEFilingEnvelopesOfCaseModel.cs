using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ConvertToEFilingEnvelopesOfCaseModel : RequestHandler<ConvertToEFilingEnvelopesOfCaseModel.Request, EFilingEnvelopesOfCaseModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToEFilingEnvelopesOfCaseModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFilingEnvelopesOfCaseModel Convert(Case @case)
        {
            var userPermissions = _mediator.CurrentUserPermissions();
            var userCanChangeFilingStatus = userPermissions.ToChangeFilingStatus;
            var userCache = _mediator.CreateUserCache(resolveAlias: true);
            var model = new EFilingEnvelopesOfCaseModel
            {
                CanEFile = _mediator.Send(new GetSystemSettings.Request()).Result.EFilingIsEnabled
            };

            model.HasClientPlaintiffOrIntervenor = @case.Parties
                .Where(x => x.PartyType == SuitCaseEntityType.Plaintiff || x.PartyType == SuitCaseEntityType.Intervenor)
                .Where(x => !x.Inactive)
                .Any(x => x.ClientType == ClientType.MvbaClient);
            model.CaseId = @case.Id;
            model.CaseControlNumber = @case.ControlNumber;
            model.CaseDetails = @case.GetCaseDetails();
            model.EFilingEnvelopes = @case.EFileTexasCaseFilingEnvelopes
                    .OrderByDescending(x => x.EFileTexasDocumentFilings.Select(y => y.StatusDate).Max())
                    .SelectMany(x => x.EFileTexasDocumentFilings)
                    .Select(x => GetEFilingEnvelopeModel(x, userCanChangeFilingStatus, userCache))
                    .ToList();

            return model;
        }

        private static EFilingEnvelopeModel GetEFilingEnvelopeModel(EFileTexasDocumentFiling filing, bool userCanChangeFilingStatus, UserCache userCache)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var envelopeModel = new EFilingEnvelopeModel();
            envelopeModel.LeadDocument = new EFileDocumentModel
            {
                Id = filing.LeadDocument.Id,
                FileName = filing.LeadDocument.FileName,
                Name = filing.LeadDocument.LegalDocument.Name
            };
            envelopeModel.Attachments = filing.Attachments
                .Select(GetEFileDocumentModel)
                .ToList();
            envelopeModel.Id = filing.EFileTexasCaseFilingEnvelope.Id;
            envelopeModel.CreateDate = filing.EFileTexasCaseFilingEnvelope.CreateDate.DisplayAs_9_23_1976();
            envelopeModel.CreatedBy = ResolveAlias(filing.EFileTexasCaseFilingEnvelope.CreatedBy.Key, userCache);
            envelopeModel.Status = string.IsNullOrEmpty(filing.EFileTexasCaseFilingEnvelope.ErrorMessage) ? filing.Status.Description : "Error";
            if (filing.EFileTexasCaseFilingEnvelope.ServiceType == EFileTexasEnvelopeServiceType.ServiceOnly && filing.Status == EFileTexasFilingStatus.Submitted)
            {
                envelopeModel.Status = "Queued for service";
            }
            envelopeModel.Reason = filing.Reason;
            envelopeModel.ReviewComments = filing.ReviewComments;
            envelopeModel.ErrorMessage = filing.EFileTexasCaseFilingEnvelope.ErrorMessage;
            envelopeModel.IsDraft = filing.Status == EFileTexasFilingStatus.Draft;
            // ReSharper restore UseObjectOrCollectionInitializer

            if (filing.DateCompleted is null)
            {
                envelopeModel.LastUpdateDate = filing.EFileTexasCaseFilingEnvelope.LastUpdatedAt.DisplayAs_9_23_1976();
                envelopeModel.LastUpdatedBy = ResolveAlias(filing.EFileTexasCaseFilingEnvelope.LastUpdatedBy.Key, userCache);
            }
            else
            {
                envelopeModel.CompleteDate = filing.DateCompleted.DisplayAs_9_23_1976();
            }

            if (!string.IsNullOrEmpty(filing.EFileTexasCaseFilingEnvelope.FilingEnvelopeId))
            {
                if (filing.EFileTexasCaseFilingEnvelope.DateSent.HasValue)
                {
                    envelopeModel.SubmitDate = filing.EFileTexasCaseFilingEnvelope.DateSent.Value.DisplayAs_9_23_1976();
                }

                envelopeModel.SubmittedBy = ResolveAlias(filing.EFileTexasCaseFilingEnvelope.Submitter?.Key, userCache);
                envelopeModel.EnvelopeNumber = filing.EFileTexasCaseFilingEnvelope.FilingEnvelopeId;
                envelopeModel.EFilingApi = filing.EFileTexasCaseFilingEnvelope.EFilingApi?.Description;
            }

            if (userCanChangeFilingStatus)
            {
                envelopeModel.CanCancel = filing.EFileTexasCaseFilingEnvelope.FilingEnvelopeId is null;
                envelopeModel.CanChangeStatusToCancelled = filing.Status == EFileTexasFilingStatus.Submitted || filing.Status == EFileTexasFilingStatus.Submitting;
                envelopeModel.CanChangeStatusToRejected = filing.Status == EFileTexasFilingStatus.Submitted || filing.Status == EFileTexasFilingStatus.Accepted || filing.Status == EFileTexasFilingStatus.Submitting;
                envelopeModel.CanChangeStatusToAccepted = filing.Status == EFileTexasFilingStatus.Submitted || filing.Status == EFileTexasFilingStatus.Correction || filing.Status == EFileTexasFilingStatus.Rejected || filing.Status == EFileTexasFilingStatus.Submitting;
            }

            return envelopeModel;
        }

        private static EFileDocumentModel GetEFileDocumentModel(EFileTexasDocument y)
        {
            return new EFileDocumentModel
            {
                Id = y.Id,
                FileName = y.FileName
            };
        }

        [CanBeNull]
        private static string ResolveAlias(string userKey, UserCache userCache)
        {
            if (userKey is null)
            {
                return null;
            }

            return userCache.TryGet(userKey)?.DisplayName ?? "Unknown";
        }

        protected override EFilingEnvelopesOfCaseModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFilingEnvelopesOfCaseModel
                {
                    Alert = alert
                };
            }
            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked
            
            return Convert(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingEnvelopesOfCaseModel>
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