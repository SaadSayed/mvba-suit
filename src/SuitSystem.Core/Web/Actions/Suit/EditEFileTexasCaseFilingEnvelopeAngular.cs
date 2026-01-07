using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Domain.eFileTexas.Messages;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class EditEFileTexasCaseFilingEnvelopeAngular : RequestHandler<EditEFileTexasCaseFilingEnvelopeAngular.Request, EFilingEnvelopeModel2>
    {
        private readonly IEFilingService _eFilingService;
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public EditEFileTexasCaseFilingEnvelopeAngular(
            IMediator mediator,
            IRepository repository,
            IEFilingService eFilingService,
            IValidationService validationService)
        {
            _mediator = mediator;
            _eFilingService = eFilingService;
            _validationService = validationService;
        }

        private EFilingEnvelopeModel2 Edit(EFileTexasCaseFilingEnvelope envelope)
        {
            var @case = envelope.Case;
            var model = _mediator.Send(new SetupEFileTexasCaseFilingEnvelopeAngular.Request(@case.Id.ToString())).Result;
            model.Id = envelope.Id;
            model.NewEFiling.EnvelopeId = envelope.Id;
            model.EnvelopeSize = _mediator.Send(new GetFilingEnvelopeSize.Request(envelope)).Result;
            model.IsLocked = envelope.Locked;
            model.IsDraft = envelope.Status == EFileTexasEnvelopeStatus.Draft;
            model.IsSubsequentFiling = !@case.IsInitialFiling;
            model.CanAddEditCaseFiling = model.IsEFilingEnabled && model.IsAttorneyMapped && model.HasDefendants;
            model.CanSelectServiceType = model.IsSubsequentFiling;
            model.ServiceType = _mediator.Send(new GetEFilingServiceTypesRadioButtonList.Request(envelope.ServiceType)).Result;

            model.EFilings = envelope.EFileTexasDocumentFilings
                .Select(x =>
                {
                    var leadDocument = x.LeadDocument;
                    var addAttachment = new AddDocumentModel();
                    var attachments = _eFilingService.GetAttachmentFilingComponents(x.Id, model.CourtCode, model).ToList();
                    if (attachments.Any())
                    {
                        if (attachments.Any(y => y.AllowMultiple) || !x.Attachments.Any())
                        {
                            addAttachment = new AddDocumentModel
                            {
                                CanAdd = !envelope.Locked,
                                FilingId = x.Id,
                                Name = "Attachment",
                                AddName = BuildName("Add Attachment", attachments.Any(y => y.Required)),
                                EFileTexasDocumentType = EFileTexasDocumentType.Attachment.Key,
                                FilingComponentCode = _eFilingService.GetAttachmentFilingCode(x.Id, model.CourtCode, model)
                            };
                        }
                    }

                    var addOtherDocuments = new List<AddDocumentModel>();
                    foreach (var component in _eFilingService.GetAdditionalFilingComponents(x.Id, model.CourtCode, model))
                    {
                        if (!(x.OtherDocuments.Any(y => y.FilingComponentCode == component.Code) && !component.AllowMultiple))
                        {
                            addOtherDocuments.Add(new AddDocumentModel
                            {
                                CanAdd = !envelope.Locked,
                                FilingId = x.Id,
                                Name = component.Name,
                                AddName = BuildName("Add " + component.Name, component.Required),
                                EFileTexasDocumentType = EFileTexasDocumentType.OtherDocument.Key,
                                FilingComponentCode = component.Code
                            });
                        }
                    }

                    return new CaseEFilingModel
                    {
                        Id = x.Id,
                        LeadDocument = new DocumentModel
                        {
                            Id = leadDocument.Id,
                            Description = leadDocument.Description ?? leadDocument.LegalDocument.Name,
                            CreateDate = leadDocument.CreateDate.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture),
                            CreatedBy = leadDocument.CreatedBy.DisplayName,
                            FileName = leadDocument.FileName
                        },
                        HasAttachments = x.Attachments.Any(),
                        Attachments = x.Attachments
                            .Select(y => GetAttachmentDocumentModel(y, x, model))
                            .ToList(),
                        OtherDocuments = x.OtherDocuments
                            .Select(y => GetOtherDocumentModel(y, x, model))
                            .ToList(),
                        HasOtherDocuments = x.OtherDocuments.Any(),
                        Comments = x.FilingSubmissionComment,
                        OptionalServices = leadDocument.OptionalServices
                            .Select(y =>
                            {
                                var opt = new StringBuilder();
                                if (y.Multiplier.HasValue)
                                {
                                    opt.Append($"{y.Multiplier}x Copies - ");
                                }

                                opt.Append(y.Description);
                                return opt.ToString();
                            })
                            .ToList(),
                        LegalDocument = leadDocument.LegalDocument.Name,
                        AddAttachment = addAttachment,
                        AddOtherDocuments = addOtherDocuments
                    };
                })
                .ToList();
            model.AddAttachment = new AddAttachmentModel
            {
                CaseId = @case.Id.ToString(),
                EnvelopeId = envelope.Id
            };

            _eFilingService.SetParties(@case, envelope, model);
            var serviceDetails = GetServiceContactServiceDetails(envelope);
            _eFilingService.SetAttorneys(@case, envelope, model, serviceDetails);

            var validations = _validationService.For<AddAttachmentModel>().GetValidations(model.AddAttachment);
            model.NewEFiling.Validation = new ValidationModel(validations);
            return model;
        }

        private Dictionary<string, ServiceContactServiceInfo> GetServiceContactServiceDetails(EFileTexasCaseFilingEnvelope envelope)
        {
            var serviceContactIdToServiceInfo = new Dictionary<string, ServiceContactServiceInfo>();
            if (!envelope.ServiceContacts.Any())
            {
                return serviceContactIdToServiceInfo; // no service contacts
            }

            if (envelope.DateSent is null || envelope.DateCancelled.HasValue || envelope.FilingEnvelopeId is null)
            {
                return serviceContactIdToServiceInfo; // not sent
            }

            if (_mediator.GetEFilingApi() != EFilingApi.USLegalPro)
            {
                return serviceContactIdToServiceInfo; // we only do this if US Legal Pro is the default api
            }

            var currentTime = _mediator.CurrentDateTime();
            if (!TryFetchEnvelopeFromUsLegalPro.EnvelopeWasSentLongEnoughAgo(currentTime, envelope.DateSent))
            {
                return serviceContactIdToServiceInfo; // too soon to request the info
            }

            if (envelope.EFileTexasDocumentFilings.Count == 1 && !string.IsNullOrEmpty(envelope.FilingGuid))
            {
                var filing = envelope.EFileTexasDocumentFilings.Single();
                if (filing.DateCompleted.HasValue && string.IsNullOrEmpty(filing.FilingGuid))
                {
                    // if there's only one filing in the envelope then we already have its filing guid
                    filing.FilingGuid = envelope.FilingGuid;
                    _mediator.SaveToSqlServer(filing);
                }
            }

            var viableFilings = envelope.EFileTexasDocumentFilings
                .Where(x => x.DateCompleted.HasValue)
                .ToList();
            if (viableFilings.Any() && viableFilings.All(x=>!string.IsNullOrEmpty(x.FilingGuid)))
            {
                // we can save time by only fetching the filings
                var viableFilingGuids = viableFilings
                    .Where(x => x.DateCompleted.HasValue)
                    .Select(x => x.FilingGuid)
                    .ToList();
                UpdateServiceContactServiceInfo(viableFilingGuids, serviceContactIdToServiceInfo, envelope.Case);
            }
            else
            {
                // we have to fetch the envelope to get the filing guids
                UpdateServiceContactServiceInfo(envelope, serviceContactIdToServiceInfo);
            }

            return serviceContactIdToServiceInfo;
        }

        private void UpdateServiceContactServiceInfo(EFileTexasCaseFilingEnvelope envelope, IDictionary<string, ServiceContactServiceInfo> serviceContactIdToServiceInfo)
        {
            if (string.IsNullOrEmpty(envelope.FilingEnvelopeId))
            {
                return; // impossible to fetch
            }
            var ulpEnvelope = _mediator.Send(new TryFetchEnvelopeFromUsLegalPro.Request(envelope.FilingEnvelopeId, ignoreCache:false)).Result;
            if (ulpEnvelope is null)
            {
                return; // couldn't fetch it
            }

            var filingDocumentIdToFilingLookup = envelope.EFileTexasDocumentFilings.ToDictionary(x => x.LeadDocument.Id.ToString(), x => x);

            var theirEnvelope = ulpEnvelope.Envelope;
            var viableFilingGuids = new List<string>();
            foreach (var reviewedLeadDocument in theirEnvelope.Filings)
            {
                var filingId = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(reviewedLeadDocument.FileName);
                if (filingId is null)
                {
                    if (theirEnvelope.Filings.Count == 1)
                    {
                        // we can get the correct filing id from the DocumentFileControlId if there's only one filing
                        filingId = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(theirEnvelope.DocumentFileControlId + ".pdf");
                    }
                }

                if (filingId is null)
                {
                    continue; // couldn't match it
                }

                if (!filingDocumentIdToFilingLookup.TryGetValue(filingId, out var filing))
                {
                    continue; // won't be able to get served info for this filing
                }
                
                if (string.IsNullOrEmpty(reviewedLeadDocument.FilingGuid))
                {
                    continue; // shouldn't happen
                }

                if (string.IsNullOrEmpty(filing.FilingGuid))
                {
                    // store the filing guid so that we don't have to fetch the envelope next time
                    filing.FilingGuid = reviewedLeadDocument.FilingGuid;
                    _mediator.SaveToSqlServer(filing);
                }

                viableFilingGuids.Add(reviewedLeadDocument.FilingGuid);
            }

            UpdateServiceContactServiceInfo(viableFilingGuids, serviceContactIdToServiceInfo, envelope.Case);
        }

        private void UpdateServiceContactServiceInfo(IEnumerable<string> eFileTexasDocumentFilingGuids, IDictionary<string, ServiceContactServiceInfo> serviceContactIdToServiceInfo, Case @case)
        {
            foreach (var filingGuid in eFileTexasDocumentFilingGuids)
            {
                var filingDetail = _mediator.Send(new TryGetEfilingDetail.Request(filingGuid, @case)).Result;
                UpdateServiceContactServiceInfo(filingDetail, serviceContactIdToServiceInfo);
            }
        }

        private static void UpdateServiceContactServiceInfo(FilingDetailResponse filingDetail, IDictionary<string, ServiceContactServiceInfo> serviceContactIdToServiceInfo)
        {
            if (filingDetail?.Case?.ServiceContacts is null || !filingDetail.Case.ServiceContacts.Any())
            {
                return; // nothing to do
            }

            foreach (var serviceContactServiceInfo in filingDetail.Case.ServiceContacts)
            {
                if (!serviceContactIdToServiceInfo.ContainsKey(serviceContactServiceInfo.EFileTexasGuid))
                {
                    serviceContactIdToServiceInfo.Add(serviceContactServiceInfo.EFileTexasGuid.ToLower(), serviceContactServiceInfo);
                }

                if (!string.IsNullOrEmpty(serviceContactServiceInfo.Email) && !serviceContactIdToServiceInfo.ContainsKey(serviceContactServiceInfo.Email.ToLower()))
                {
                    serviceContactIdToServiceInfo.Add(serviceContactServiceInfo.Email.ToLower(), serviceContactServiceInfo);
                }

                if (!string.IsNullOrEmpty(serviceContactServiceInfo.LastName) && !string.IsNullOrEmpty(serviceContactServiceInfo.LastName))
                {
                    var nameParts = ParseDefendantNameAngular.Parse(serviceContactServiceInfo.FirstName + " " + serviceContactServiceInfo.LastName);
                    var key = nameParts.GivenName.ToLower() + "|" + nameParts.Surname.ToLower();
                    if (serviceContactIdToServiceInfo.ContainsKey(key))
                    {
                        continue;
                    }
                    serviceContactIdToServiceInfo.Add(nameParts.GivenName.ToLower() + "|" + nameParts.Surname.ToLower(), serviceContactServiceInfo);
                }
            }
        }

        private DocumentModel GetOtherDocumentModel(EFileTexasDocument y, EFileTexasDocumentFiling x, EFilingEnvelopeModel2 model)
        {
            return new DocumentModel
            {
                Id = y.Id,
                FileName = y.FileName,
                CreateDate = y.CreateDate.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture),
                CreatedBy = _mediator.Send(new ResolveUserAlias.Request(y.CreatedBy)).Result.DisplayName,
                Description = y.Description,
                DocumentDetails = _eFilingService.GetAdditionalFilingComponentName(x.Id, model.CourtCode, y.FilingComponentCode, model)
            };
        }

        private DocumentModel GetAttachmentDocumentModel(EFileTexasDocument y, EFileTexasDocumentFiling x, EFilingEnvelopeModel2 model)
        {
            return new DocumentModel
            {
                Id = y.Id,
                FileName = y.FileName,
                CreateDate = y.CreateDate.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture),
                CreatedBy = _mediator.Send(new ResolveUserAlias.Request(y.CreatedBy)).Result.DisplayName,
                Description = y.Description,
                DocumentDetails = _eFilingService.GetDocumentTypeDescriptionFor(x.Id, model.CourtCode, y.DocumentTypeCode, model)
            };
        }

        private static string BuildName(string name, bool isRequired)
        {
            return isRequired ? name + " (Required)" : name;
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

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.EFileTexasCaseFilingEnvelopeId); // checked

            return Edit(envelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingEnvelopeModel2>
        {
            public Request([NotNull] string eFileTexasCaseFilingEnvelopeId)
            {
                EFileTexasCaseFilingEnvelopeId = eFileTexasCaseFilingEnvelopeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string EFileTexasCaseFilingEnvelopeId { get; }
        }
    }
}