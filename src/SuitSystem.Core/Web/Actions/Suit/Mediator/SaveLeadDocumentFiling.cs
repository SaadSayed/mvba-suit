using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class SaveLeadDocumentFiling : RequestHandler<SaveLeadDocumentFiling.Request, SavedModelWithStringId>
    {
        private readonly IEFileTexasFileSystemService _eFileTexasFileSystemService;
        private readonly IEFilingService _eFilingService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveLeadDocumentFiling(
            IMediator mediator,
            IEFileTexasFileSystemService eFileTexasFileSystemService,
            IEFilingService eFilingService)
        {
            _mediator = mediator;
            _eFileTexasFileSystemService = eFileTexasFileSystemService;
            _eFilingService = eFilingService;
        }

        private SavedModelWithStringId UploadFile(IHaveCreateLeadDocumentInfo model, IHttpPostedFileBaseWrapper file)
        {
            var @case = _mediator.GetSuitCase(model.CaseId);
            var alert = _eFilingService.ValidateUploadedFile(file, @case);
            if (alert.IsError())
            {
                return new SavedModelWithStringId
                {
                    Alert = alert
                };
            }

            alert = _eFilingService.ValidateLeadDocumentParameters(model);
            if (alert.IsError())
            {
                return new SavedModelWithStringId
                {
                    Alert = alert
                };
            }

            if (file.HavePostedFile && file.ContentLength > 0)
            {
                var currentDateTime = _mediator.CurrentDateTime();
                var user = _mediator.CurrentUser();

                // ReSharper disable once PossibleNullReferenceException
                var legalDocument = _mediator.GetLegalDocument(model.LegalDocument.SelectedValue.Id); // checked
                var filingCode = ConvertCaseToCivilCaseFiling.GetDocumentFilingCode(@case, legalDocument);
                var courtCode = model.CourtCode;

                var componentCodes = _mediator.Send(new GetEFileTexasFilingComponentCodes.Request(courtCode, filingCode)).Result;
                if (componentCodes.Item2.HasErrors)
                {
                    // aeridyAndDevLogger.Error("Unable to create envelope for case " + @case.ControlNumber + " - cannot get component codes for court " + courtCode + " using filing code " + filingCode + " - " + componentCodes);
                    return new SavedModelWithStringId
                    {
                        Alert = Alert.Failure("Unable to create envelope - cannot get component codes for court " + courtCode + " using filing code " + filingCode)
                    };
                }

                if (componentCodes.Item1.All(x => x.Name != EFileTexasDocumentType.LeadDocument.NameFromXml))
                {
                    // aeridyAndDevLogger.Error("Error uploading efiling to case " + @case.ControlNumber + " - @aeridy No Lead Document filing component code configured for " + courtCode + " " + legalDocument.Name);
                    return new SavedModelWithStringId
                    {
                        Alert = Alert.Failure("Unable to create envelope - cannot get component codes for court " + courtCode + " using filing code " + filingCode + " and name "+ EFileTexasDocumentType.LeadDocument.NameFromXml)
                    };
                }

                var eFileTexasDocumentTypeCode = componentCodes.Item1.FirstOrDefault(x => x.Name == EFileTexasDocumentType.LeadDocument.NameFromXml)?.Code;

                var eFileTexasDocument = new EFileTexasDocument
                {
                    EFileTexasDocumentType = EFileTexasDocumentType.LeadDocument,
                    LegalDocument = legalDocument,
                    FilingComponentCode = eFileTexasDocumentTypeCode,
                    FileName = GenerateAndSaveSuitTemplate.GetSanitizedFileName(file.FileName),
                    CreateDate = currentDateTime,
                    CreatedBy = user,
                    Description = model.Description
                };

                model.OptionalServices.Where(x => x.Selected)
                    .Select(GetEFileTexasLeadDocumentOptionalService)
                    .ForEach(eFileTexasDocument.OptionalServices.Add);

                EFileTexasCaseFilingEnvelope envelope;
                if (model.EnvelopeId == 0)
                {
                    var result = _eFilingService.CreateNewEFileTexasEnvelope(@case.Id, model.FilingAttorney.SelectedValue?.Id??0);
                    if (!result.Item2.IsValid)
                    {
                        return new SavedModelWithStringId
                        {
                            Alert = Alert.Failure(result.Item2.ToString())
                        };
                    }

                    envelope = result.Item1;
                }
                else
                {
                    envelope = _mediator.GetEFileTexasCaseFilingEnvelope(model.EnvelopeId);
                }

                envelope.LastUpdatedAt = currentDateTime;
                envelope.LastUpdatedBy = user;

                if (string.IsNullOrEmpty(model.Comments) && !(@case.FilingCounty is null))
                {
                    var envelopeLevelCommentConfiguration = _mediator.Send(new GetCourtEnvelopeLevelCommentConfiguration.Request(@case.FilingCounty.EFileTexasCourt.Code)).Result;
                    if (envelopeLevelCommentConfiguration.Item2.IsValid)
                    {
                        if (envelopeLevelCommentConfiguration.Item1 == OptionalRequiredNotAllowed.Required)
                        {
                            return new SavedModelWithStringId
                            {
                                Alert = Alert.Failure("Comment is required by the court.")
                            };
                        }
                    }
                }

                var directoryStructureForFile = _eFileTexasFileSystemService.GetDirectoryStructureForFiling(@case, envelope.EnvelopeName, EFilingService.BaseDirectoryKey);
                var eFileTexasDocumentFiling = new EFileTexasDocumentFiling
                {
                    FilingName = directoryStructureForFile.FilingName,
                    FilingSubmissionComment = model.Comments,
                    Status = EFileTexasFilingStatus.Draft
                };
                envelope.EFileTexasDocumentFilings.Add(eFileTexasDocumentFiling);
                var saveFilingAlert = _mediator.SaveToSqlServer(eFileTexasDocumentFiling);
                if (!saveFilingAlert.IsSuccess())
                {
                    return new SavedModelWithStringId
                    {
                        Alert = saveFilingAlert
                    };
                }

                eFileTexasDocumentFiling.EFileTexasDocuments.Add(eFileTexasDocument);
                var saveDocumentAlert = _mediator.SaveToSqlServer(eFileTexasDocument);
                if (!saveDocumentAlert.IsSuccess())
                {
                    return new SavedModelWithStringId
                    {
                        Alert = saveDocumentAlert
                    };
                }

                foreach (var optionalService in eFileTexasDocument.OptionalServices)
                {
                    var saveOptionalServiceAlert = _mediator.SaveToSqlServer(optionalService);
                    if (!saveOptionalServiceAlert.IsSuccess())
                    {
                        return new SavedModelWithStringId
                        {
                            Alert = Alert.Failure(saveOptionalServiceAlert.Text)
                        };
                    }
                }

                var saveEnvelopeAlert = _mediator.SaveToSqlServer(envelope);
                if (!saveEnvelopeAlert.IsSuccess())
                {
                    return new SavedModelWithStringId
                    {
                        Alert = Alert.Failure(saveEnvelopeAlert.Text)
                    };
                }

                var fileName = _eFileTexasFileSystemService.GetFileName(eFileTexasDocument);
                var path = Path.Combine(_eFileTexasFileSystemService.GetFilingDirectory(eFileTexasDocumentFiling, @case, EFilingService.BaseDirectoryKey), fileName);

                using (new AppPoolUserImpersonator())
                {
                    file.SaveAs(path);
                }

                return new SavedModelWithStringId
                {
                    Id = envelope.Id.ToString(),
                    Alert = Alert.Success("Successfully created a new e-filing envelope")
                };
            }

            return new SavedModelWithStringId
            {
                Alert = Alert.Failure("Error uploading the file")
            };
        }

        private static EFileTexasLeadDocumentOptionalService GetEFileTexasLeadDocumentOptionalService(SimpleEFileTexasCodeModel x)
        {
            return new EFileTexasLeadDocumentOptionalService
            {
                Description = x.Name,
                Code = x.Code,
                Multiplier = x.Multiplier
            };
        }

        protected override SavedModelWithStringId Handle(Request request)
        {
            return UploadFile(request.Model, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SavedModelWithStringId>
        {
            public Request(IHaveCreateLeadDocumentInfo model, IHttpPostedFileBaseWrapper file)
            {
                Model = model;
                File = file;
            }

            public IHaveCreateLeadDocumentInfo Model { get; }
            public IHttpPostedFileBaseWrapper File { get; }
        }
    }
}