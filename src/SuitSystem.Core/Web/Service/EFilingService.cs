using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.NamedConstant;

using TexasCourtFiling.Domain.eFileTexas;

using Defendant = SuitSystem.Core.Domain.Defendant;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Core.Web.Service
{
    public interface IEFilingService
    {
        Alert ValidateUploadedFile(IHttpPostedFileBaseWrapper file, Case @case);
        Alert ValidateLeadDocumentParameters(IHaveCreateLeadDocumentInfo newEFiling);
        Tuple<EFileTexasCaseFilingEnvelope, Notification> CreateNewEFileTexasEnvelope(int id, int signingAttorneyId);
        IEnumerable<CourtFilingComponentInfo> GetAttachmentFilingComponents(int eFileTexasFilingId, string courtCode, EFilingEnvelopeModel2 model);
        string GetAttachmentFilingCode(int eFileTexasFilingId, string courtCode, EFilingEnvelopeModel2 model);
        IEnumerable<CourtFilingComponentInfo> GetAdditionalFilingComponents(int eFileTexasFilingId, string courtCode, EFilingEnvelopeModel2 model);
        string GetAdditionalFilingComponentName(int eFileTexasFilingId, string courtCode, string filingComponentCode, EFilingEnvelopeModel2 model);
        string GetDocumentTypeDescriptionFor(int eFileTexasFilingId, string courtCode, string documentTypeCode, EFilingEnvelopeModel2 model);
        void SetParties(Case @case, EFileTexasCaseFilingEnvelope envelope, EFilingEnvelopeModel2 model);
        void SetAttorneys(Case @case, EFileTexasCaseFilingEnvelope envelope, EFilingEnvelopeModel2 model, Dictionary<string, ServiceContactServiceInfo> serviceDetails);
    }

    [UsedImplicitly]
    public class EFilingService : IEFilingService
    {
        public const string BaseDirectoryKey = "SuitSystem.UploadTexFilingsDirectory";
        private const string TheFileNameMustContainTheControlNumberOrTheCauseNumber = "The file name must contain the control number ({0}) or the cause number{1}.";
        public const string DocumentTypeCannotBeEmptyPleaseSelectADocumentTypeAndTryAgainMessage = "Document Type cannot be blank. Please select a document type and try again.";

        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IEFileTexasCachedInfoCommon _common;
        private readonly IEFileTexasFileSystemService _eFileTexasFileSystemService;
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public EFilingService(
            IMediator mediator,
            IEFileTexasFileSystemService eFileTexasFileSystemService,
            ISaveService saveService,
            IEFileTexasCachedInfoCommon common)
        {
            _mediator = mediator;
            _eFileTexasFileSystemService = eFileTexasFileSystemService;
            _saveService = saveService;
            _common = common;
        }

        public Alert ValidateUploadedFile(IHttpPostedFileBaseWrapper file, Case @case)
        {
            if (file?.HavePostedFile != true || file.FileName is null)
            {
                return Alert.Failure("Error uploading the file. Please try again.");
            }

            var fileDetail = new FileDetail();
            if (file.HavePostedFile)
            {
                fileDetail.name = file.FileName;
                fileDetail.size = file.ContentLength;
                fileDetail.type = file.ContentType;
            }

            if (fileDetail.name is null)
            {
                return Alert.Failure("Error uploading the file. Could not retrieve the file name");
            }

            if (!fileDetail.FileNameContainsControlNumberOrCauseNumber(@case))
            {
                return Alert.Failure(string.Format(TheFileNameMustContainTheControlNumberOrTheCauseNumber, @case.ControlNumber, string.IsNullOrEmpty(@case.CauseNumber) ? "" : " (" + @case.CauseNumber + ")"));
            }

            return Alert.Empty();
        }

        public Alert ValidateLeadDocumentParameters(IHaveCreateLeadDocumentInfo newEFiling)
        {
            if (newEFiling.FilingAttorney.SelectedValue?.Id == 0)
            {
                return Alert.Failure("Please select a signing attorney and try again.");
            }

            if (newEFiling.LegalDocument.SelectedValue?.Id == 0)
            {
                return Alert.Failure(DocumentTypeCannotBeEmptyPleaseSelectADocumentTypeAndTryAgainMessage);
            }

            if (newEFiling.OptionalServices.Where(x => x.Selected).Any(x => x.HasMultiplier && !x.Multiplier.HasValue))
            {
                var missingMultipliers = newEFiling.OptionalServices.Where(x => x.Selected).Where(x => x.HasMultiplier && !x.Multiplier.HasValue).Select(x => x.Name).ToList().CombineAsEnglishSentence();
                return Alert.Failure("Error uploading the file. Additional Service" + (missingMultipliers.Length > 1 ? "s" : "") + " " + missingMultipliers + " must have a multiplier value.");
            }

            if (newEFiling.OptionalServices.Where(x => !x.Selected).Any(x => x.IsRequired))
            {
                var missingRequired = newEFiling.OptionalServices.Where(x => !x.Selected).Where(x => x.IsRequired).Select(x => x.Name).ToList().CombineAsEnglishSentence();
                return Alert.Failure("Error uploading the file. Additional Service" + (missingRequired.Length > 1 ? "s" : "") + " " + missingRequired + " is required by the court.");
            }

            return Alert.Empty();
        }

        public Tuple<EFileTexasCaseFilingEnvelope, Notification> CreateNewEFileTexasEnvelope(int id, int signingAttorneyId)
        {
            var @case = _mediator.GetSuitCase(id);
            var currentDateTime = _mediator.CurrentDateTime();
            var user = _mediator.CurrentUser();
            var directoryStructure = _eFileTexasFileSystemService.GetDirectoryStructureForEnvelope(@case, BaseDirectoryKey);
            var eFileTexasCaseFilingEnvelope = new EFileTexasCaseFilingEnvelope
            {
                Case = @case,
                CreateDate = currentDateTime,
                CreatedBy = user,
                EnvelopeName = directoryStructure.FilingName,
                LastUpdatedAt = currentDateTime,
                LastUpdatedBy = user,
                ServiceType = EFileTexasEnvelopeServiceType.FileAndServe
            };
            var attorney = signingAttorneyId > 0 ? _mediator.GetAttorney(signingAttorneyId) : null;
            eFileTexasCaseFilingEnvelope.SigningAttorney = attorney;
            var saveNotification = _mediator.SaveToSqlServer(eFileTexasCaseFilingEnvelope).ToNotification();
            var result = new Tuple<EFileTexasCaseFilingEnvelope, Notification>(eFileTexasCaseFilingEnvelope, saveNotification);
            if (!saveNotification.IsValid)
            {
                Directory.Delete(directoryStructure.FilePath);
            }

            return result;
        }

        public IEnumerable<CourtFilingComponentInfo> GetAdditionalFilingComponents(int eFileTexasFilingId, string courtCode, EFilingEnvelopeModel2 model)
        {
            var filingCode = GetFilingCode(eFileTexasFilingId, model);
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(filingCode))
            {
                return new List<CourtFilingComponentInfo>();
            }

            var result = _mediator.Send(new GetEFileTexasFilingComponentCodes.Request(courtCode, filingCode)).Result;
            if (!result.Item2.IsValid)
            {
                return new List<CourtFilingComponentInfo>();
            }

            var additionalFilingComponents = result.Item1
                .Where(x => x.Code != ConvertCaseToCivilCaseFiling.StandAloneDocumentCode) // stand alone document cannot be attachment per Aeridy
                .Where(x => x.Name != EFileTexasDocumentType.LeadDocument.NameFromXml && x.Name != EFileTexasDocumentType.Attachment.NameFromXml);
            return additionalFilingComponents;
        }

        [CanBeNull]
        private string GetFilingCode(int filingId, EFilingEnvelopeModel2 model)
        {
            var filing = _mediator.TryGetEFileTexasDocumentFiling(filingId);
            if (filing is null)
            {
                return null;
            }

            string documentFilingCode = null;
            try
            {
                documentFilingCode = ConvertCaseToCivilCaseFiling.GetDocumentFilingCode(filing.EFileTexasCaseFilingEnvelope.Case, filing.LeadDocument.LegalDocument);
            }
            // ReSharper disable once EmptyGeneralCatchClause
            catch
            {
                model.BadDocumentFilingCode = true;
            }

            return documentFilingCode;

        }

        public string GetDocumentTypeDescriptionFor(int eFileTexasFilingId, string courtCode, string documentTypeCode, EFilingEnvelopeModel2 model)
        {
            var filingCode = GetFilingCode(eFileTexasFilingId, model);
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(filingCode))
            {
                return "";
            }

            var result = _mediator.Send(new GetEFileTexasDocumentTypes.Request(courtCode, filingCode)).Result;
            if (!result.Item2.IsValid)
            {
                return "";
            }

            var match = result.Item1.FirstOrDefault(x => x.Code == documentTypeCode);
            if (match is null)
            {
                return "";
            }

            return match.Name;
        }

        public string GetAdditionalFilingComponentName(int eFileTexasFilingId, string courtCode, string filingComponentCode, EFilingEnvelopeModel2 model)
        {
            var eFileTexasConfigurations = GetAdditionalFilingComponents(eFileTexasFilingId, courtCode, model);
            return eFileTexasConfigurations.FirstOrDefault(x => x.Code == filingComponentCode)?.Name;
        }

        public string GetAttachmentFilingCode(int eFileTexasFilingId, string courtCode, EFilingEnvelopeModel2 model)
        {
            var filingCode = GetFilingCode(eFileTexasFilingId, model);
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(filingCode))
            {
                return "";
            }

            var result = _mediator.Send(new GetEFileTexasFilingComponentCodes.Request(courtCode, filingCode)).Result;
            return result.Item2.IsValid ? result.Item1.FirstOrDefault(x => x.Name == EFileTexasDocumentType.Attachment.NameFromXml)?.Code ?? "" : "";
        }

        public IEnumerable<CourtFilingComponentInfo> GetAttachmentFilingComponents(int eFileTexasFilingId, string courtCode, EFilingEnvelopeModel2 model)
        {
            var filingCode = GetFilingCode(eFileTexasFilingId, model);
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(filingCode))
            {
                return new List<CourtFilingComponentInfo>();
            }

            var result = _mediator.Send(new GetEFileTexasFilingComponentCodes.Request(courtCode, filingCode)).Result;
            if (!result.Item2.IsValid)
            {
                return new List<CourtFilingComponentInfo>();
            }

            return result.Item1.Where(x => x.Name == EFileTexasDocumentType.Attachment.NameFromXml);
        }

        public void SetParties(Case @case, EFileTexasCaseFilingEnvelope envelope, EFilingEnvelopeModel2 model)
        {
            var potentialSubsequentFilingParties = @case.Parties.Where(x => !x.Inactive).ToList();
            var numOriginalPotentialSubsequentFilingParties = potentialSubsequentFilingParties.Count;
            var potentialSubsequentFilingDefendants = @case.Defendants.Where(x => !x.Inactive).ToList();
            var numOriginalPotentialSubsequentFilingDefendants = potentialSubsequentFilingDefendants.Count;
            "sheriff-names".TryGetFromSessionStorage(() => _mediator.GetAllLawOfficers()
                .Select(x => new LawOfficerEFileModel(x.Name, x.Inactive, x.County.Name, x.LawOfficerType.Description)).ToList());

            var subsequentFilingParticipants = potentialSubsequentFilingParties
                .Select(GetEFilingPartyModel)
                .Concat(potentialSubsequentFilingDefendants.Select(GetEFilingPartyModel))
                .ToList();

            if (model.IsSubsequentFiling && envelope.Status == EFileTexasEnvelopeStatus.Draft)
            {
                var caseResult = _mediator.GetCaseFromEFileTexas(@case);
                if (!caseResult.Item2.IsValid)
                {
                    var text = caseResult.Item2.ToString();
                    if (text.Contains("multiple"))
                    {
                        model.HasMultipleMatchError = true;
                    }

                    model.Alert = Alert.Failure(text);
                }

                if (caseResult.Item2.IsValid && !(caseResult.Item1 is null))
                {
                    model.IsSameCauseNumber = VerifyCauseNumber(@case, caseResult, model);

                    var remainingCaseParticipants = !(caseResult.Item1.Participants is null) ? caseResult.Item1.Participants.Where(x => x.RoleCode != "ATTY").ToList() : new List<CaseParticipant>();
                    var matchingCaseParties = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(remainingCaseParticipants, @case);
                    foreach (var (party, caseParticipant) in matchingCaseParties)
                    {
                        potentialSubsequentFilingParties.Remove(party);
                        remainingCaseParticipants.Remove(caseParticipant);
                    }

                    var matchingCaseDefendants = ParticipantTools.MatchSuitDefendantsToEFilingCaseParticipants(remainingCaseParticipants, @case);
                    foreach (var (defendant, caseParticipant) in matchingCaseDefendants)
                    {
                        potentialSubsequentFilingDefendants.Remove(defendant);
                        remainingCaseParticipants.Remove(caseParticipant);
                    }

                    if (EnvironmentExtensions.IsProductionServer())
                    {
                        var details = Environment.NewLine + Environment.NewLine + "Matched the following case parties:" + Environment.NewLine + Environment.NewLine;

                        foreach (var (party, bestMatch) in matchingCaseParties)
                        {
                            details += party.Name + " -to- " + ParticipantTools.GetRawNameFromParticipant(bestMatch) + Environment.NewLine;
                        }

                        if (matchingCaseDefendants.Any())
                        {
                            details += Environment.NewLine + Environment.NewLine + "Matched the following case defendants:" + Environment.NewLine + Environment.NewLine;
                            foreach (var (defendant, bestMatch) in matchingCaseDefendants)
                            {
                                details += defendant.Name + " -to- " + ParticipantTools.GetRawNameFromParticipant(bestMatch) + Environment.NewLine;
                            }
                        }

                        if (potentialSubsequentFilingParties.Any())
                        {
                            details += Environment.NewLine + Environment.NewLine;

                            details += "Did not match the following suit parties:" + Environment.NewLine + Environment.NewLine;
                            foreach (var party in potentialSubsequentFilingParties)
                            {
                                details += party.Name + Environment.NewLine;
                            }
                        }

                        if (potentialSubsequentFilingDefendants.Any())
                        {
                            details += Environment.NewLine + Environment.NewLine;

                            details += "Did not match the following suit defendants:" + Environment.NewLine + Environment.NewLine;
                            foreach (var defendant in potentialSubsequentFilingDefendants)
                            {
                                details += defendant.Name + Environment.NewLine;
                            }
                        }

                        if (remainingCaseParticipants.Any())
                        {
                            details += Environment.NewLine + Environment.NewLine + "Did not match the following efile case participants:" + Environment.NewLine + Environment.NewLine;
                            foreach (var participant in remainingCaseParticipants)
                            {
                                details += ParticipantTools.GetRawNameFromParticipant(participant) + Environment.NewLine;
                            }
                        }

                        try
                        {
                            var partiesSuffix = (potentialSubsequentFilingParties.Any() ? potentialSubsequentFilingParties.Count == numOriginalPotentialSubsequentFilingParties ? "matched-no" : "matched-some" : "matched-all") + "-parties";
                            var defendantsSuffix = (potentialSubsequentFilingDefendants.Any() ? potentialSubsequentFilingDefendants.Count == numOriginalPotentialSubsequentFilingDefendants ? "matched-no" : "matched-some" : "matched-all") + "-defendants";
                            var remainingSuffix = remainingCaseParticipants.Any() ? ".with-extras" : "";
                            var filePath = _common.CacheService
                                .CreateCachedFilePath("case_" + @case.ControlNumber + ".match"
                                                      + "." + partiesSuffix
                                                      + "." + defendantsSuffix
                                                      + remainingSuffix
                                                      + ".txt");
                            IoCUtility.GetInstance<IFileSystemService>().Writefile(filePath, details);
                        }
                        catch
                        {
                            // ignored
                        }
                    }

                    subsequentFilingParticipants = potentialSubsequentFilingParties
                        .Select(GetEFilingPartyModel)
                        .Concat(potentialSubsequentFilingDefendants.Select(GetEFilingPartyModel))
                        .ToList();
                }

                foreach (var participant in envelope.SubsequentFilingParticipants.ToList()
                             .Where(x => subsequentFilingParticipants.All(y => y.Id != x.ParticipantId)))
                {
                    _saveService.Delete<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant>(participant.Id);
                    envelope.SubsequentFilingParticipants.Remove(participant);
                }
            }

            model.IsIndexedCase = @case.IsIndexedCase;
            if (model.IsSubsequentFiling && model.IsIndexedCase && subsequentFilingParticipants.Any())
            {
                model.Parties = subsequentFilingParticipants;
            }

            model.Parties.ForEach(x =>
            {
                x.EnvelopeId = envelope.Id;
                x.IsDisabled = envelope.Status != EFileTexasEnvelopeStatus.Draft;
                x.Selected = envelope.SubsequentFilingParticipants.Any(y => y.ParticipantId == x.Id);
            });
        }

        private static EFilingPartyModel GetEFilingPartyModel(Defendant x)
        {
            return new EFilingPartyModel
            {
                Name = x.Name,
                Id = x.Id
            };
        }

        private static EFilingPartyModel GetEFilingPartyModel(Party x)
        {
            return new EFilingPartyModel
            {
                Name = x.Name,
                Id = x.Id
            };
        }

        public void SetAttorneys(Case @case, EFileTexasCaseFilingEnvelope envelope, EFilingEnvelopeModel2 model, Dictionary<string, ServiceContactServiceInfo> serviceDetails)
        {
            var adLitemAttorneys = _mediator.Send(new GetAdLitemAttorneys.Request(@case)).Result;
            var defendantAttorneys = _mediator.Send(new GetDefendantAttorneys.Request(@case)).Result;
            var partyAttorneys = _mediator.Send(new GetNonMvbaClientAttorneys.Request(@case)).Result;
            var attorneyModels = new List<EFilingAttorneyModel>();
            var signingAttorney = @case.SigningAttorney;

            if (!(signingAttorney is null))
            {
                attorneyModels.Add(new EFilingAttorneyModel
                {
                    Name = signingAttorney.Name,
                    EFileTexasServiceContactGuid = signingAttorney.EFileTexasServiceContactGuid,
                    EFileTexasServiceContactEmail = signingAttorney.EFileTexasServiceContactEmail,
                    Section = AttorneyType.Signing.Key,
                    Id = signingAttorney.Id,
                    ServiceInfo = ""
                });
            }

            var answersWithoutDefendants = @case.Answers.Where(x => !x.Defendants.Any()).ToList();
            if (answersWithoutDefendants.Any())
            {
                aeridyAndDeveloperLogger.Error("Case " + @case.ControlNumber + " has an answer that does not have any linked defendants. It needs to be removed or it will cause exceptions." + Environment.NewLine
                                               + @"select *
from answer a
left join DefendantAnswer da on da.Answer_id = a.Id
where da.Defendant_id is null

-- http://impact/#/answer/" + @case.Id + "/" + answersWithoutDefendants.First().Id + "/edit");
            }

            attorneyModels.AddRange(adLitemAttorneys.Select(attorney =>
            {
                var answer = @case.Answers
                    .Where(x => !(x.Attorney is null))
                    .Where(x => x.Defendants.Any())
                    // ReSharper disable once PossibleNullReferenceException
                    .FirstOrDefault(x => x.Attorney.EFileTexasServiceContactGuid == attorney.EFileTexasServiceContactGuid && x.Attorney.Name == attorney.Name);
                return new EFilingAttorneyModel
                {
                    Name = attorney.Name,
                    EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid,
                    EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail == "Yes" ? null : attorney.EFileTexasServiceContactEmail,
                    Section = AttorneyType.AdLitem.Key,
                    CaseId = @case.Id,
                    DefendantId = answer?.Defendants.FirstOrDefault()?.Id ?? 0,
                    AnswerId = answer?.Id ?? 0,
                    ServiceInfo = GetServiceInfo(attorney.EFileTexasServiceContactGuid, attorney.EFileTexasServiceContactEmail ?? attorney.EmailAddress, attorney.Name, serviceDetails)
                };
            }));
            AddDefendantAttorneys(@case, serviceDetails, attorneyModels, defendantAttorneys);
            attorneyModels.AddRange(partyAttorneys.Select(attorney =>
            {
                var party = @case.Parties.Where(x => !(x.ExternalAttorney is null)).First(x => x.ExternalAttorney.EFileTexasServiceContactGuid == attorney.EFileTexasServiceContactGuid && x.ExternalAttorney.Name == attorney.Name);
                return new EFilingAttorneyModel
                {
                    Name = attorney.Name,
                    EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid,
                    EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail == "Yes" ? null : attorney.EFileTexasServiceContactEmail,
                    Section = AttorneyType.NonMvba.Key,
                    PartyId = party.Id,
                    ServiceInfo = GetServiceInfo(attorney.EFileTexasServiceContactGuid, attorney.EFileTexasServiceContactEmail, attorney.Name, serviceDetails)
                };
            }));

            AddInterestedAttorneys(@case, model, serviceDetails, attorneyModels);

            var result = attorneyModels
                .Where(x => string.IsNullOrEmpty(x.EFileTexasServiceContactEmail) && string.IsNullOrEmpty(x.EFileTexasServiceContactGuid))
                .ToList();

            // keep only 1 copy of each attorney by email|guid
            result.AddRange(attorneyModels
                .Where(x => !string.IsNullOrEmpty(x.EFileTexasServiceContactEmail))
                .GroupBy(x => new
                {
                    x.EFileTexasServiceContactEmail,
                    x.EFileTexasServiceContactGuid
                })
                .Select(x => x.First()));

            AddServiceOnlyServiceContacts(envelope, serviceDetails, result);

            var knownGuidLookup = result
                .Select(x => x.EFileTexasServiceContactGuid)
                .Where(x => !(x is null))
                .ToHashSet();

            var unknownGuids = envelope.ServiceContacts
                .Where(x => !knownGuidLookup.Contains(x.ServiceContactGuid) && string.IsNullOrEmpty(x.Email))
                .ToList();

            var removed = false;
            foreach (var unknownServiceContact in unknownGuids)
            {
                removed = true;
                _saveService.Delete<EFileTexasCaseFilingEnvelopeServiceContact>(unknownServiceContact.Id);
                envelope.ServiceContacts.Remove(unknownServiceContact);
            }

            if (removed)
            {
                _mediator.SaveToSqlServer(envelope);
            }

            if (!model.PreventSubmit)
            {
                model.PreventSubmit = !_mediator.Send(new CanSubmitFiling.Request(@case)).Result.Item1;
            }

            if (result.Any(x => x.Section != AttorneyType.Signing.Key))
            {
                model.AdLitemAttorneys = result.Where(x => x.Section == AttorneyType.AdLitem.Key)
                    .OrderBy(x => x.Name)
                    .ForEach(x =>
                    {
                        x.IsDisabled = IsDisabled(envelope, x);
                        x.EnvelopeId = envelope.Id;
                        x.Selected = envelope.ServiceContacts.Any(y => !string.IsNullOrEmpty(x.EFileTexasServiceContactGuid) && y.ServiceContactGuid == x.EFileTexasServiceContactGuid || !string.IsNullOrEmpty(x.EFileTexasServiceContactEmail) && y.Email == x.EFileTexasServiceContactEmail);
                    })
                    .ToList();
                model.NonMvbaAttorneys = result.Where(x => x.Section == AttorneyType.NonMvba.Key)
                    .OrderBy(x=>x.Name)
                    .ForEach(x =>
                    {
                        x.IsDisabled = IsDisabled(envelope, x);
                        x.EnvelopeId = envelope.Id;
                        x.Selected = envelope.ServiceContacts.Any(y => !string.IsNullOrEmpty(x.EFileTexasServiceContactGuid) && y.ServiceContactGuid == x.EFileTexasServiceContactGuid || !string.IsNullOrEmpty(x.EFileTexasServiceContactEmail) && y.Email == x.EFileTexasServiceContactEmail);
                    })
                    .ToList();
                model.DefendantAttorneys = result.Where(x => x.Section == AttorneyType.Defendant.Key)
                    .OrderBy(x => x.Name)
                    .ForEach(x =>
                    {
                        x.IsDisabled = IsDisabled(envelope, x);
                        x.EnvelopeId = envelope.Id;
                        x.Selected = envelope.ServiceContacts.Any(y => !string.IsNullOrEmpty(x.EFileTexasServiceContactGuid) && y.ServiceContactGuid == x.EFileTexasServiceContactGuid || !string.IsNullOrEmpty(x.EFileTexasServiceContactEmail) && y.Email == x.EFileTexasServiceContactEmail);
                    })
                    .ToList();
                model.InterestedAttorneys = result.Where(x => x.Section == AttorneyType.Interested.Key)
                    .OrderBy(x => x.Name)
                    .ForEach(x =>
                    {
                        x.IsDisabled = IsDisabled(envelope, x);
                        x.EnvelopeId = envelope.Id;
                        x.Selected = envelope.ServiceContacts.Any(y => !string.IsNullOrEmpty(x.EFileTexasServiceContactGuid) && y.ServiceContactGuid == x.EFileTexasServiceContactGuid || !string.IsNullOrEmpty(x.EFileTexasServiceContactEmail) && y.Email == x.EFileTexasServiceContactEmail);
                    })
                    .ToList();
                model.ServiceOnly = result.Where(x => x.Section == AttorneyType.ServiceOnly.Key)
                    .OrderBy(x => x.Name)
                    .ForEach(x =>
                    {
                        x.IsDisabled = IsDisabled(envelope, x);
                        x.EnvelopeId = envelope.Id;
                        x.Selected = envelope.ServiceContacts.Any(y => y.Email == x.EFileTexasServiceContactEmail);
                    })
                    .ToList();
                model.HasAttorneys = model.AdLitemAttorneys.Any() || model.NonMvbaAttorneys.Any() || model.DefendantAttorneys.Any() || model.InterestedAttorneys.Any() || model.ServiceOnly.Any();
            }
        }

        private void AddDefendantAttorneys(Case @case, IReadOnlyDictionary<string, ServiceContactServiceInfo> serviceDetails, List<EFilingAttorneyModel> attorneyModels, IEnumerable<NonMvbaAttorney> defendantAttorneys)
        {
            var collection = defendantAttorneys
                .Select(attorney =>
                {
                    var answer = @case.Answers
                        .Where(x => x.Defendants.Any())
                        .Where(x => !(x.Attorney is null))
                        .FirstOrDefault(x => x.Attorney.EFileTexasServiceContactGuid == attorney.EFileTexasServiceContactGuid && x.Attorney.Name == attorney.Name);
                    return new EFilingAttorneyModel
                    {
                        Name = attorney.Name,
                        EFileTexasServiceContactGuid = attorney.EFileTexasServiceContactGuid,
                        EFileTexasServiceContactEmail = attorney.EFileTexasServiceContactEmail == "Yes" ? null : attorney.EFileTexasServiceContactEmail ?? attorney.EmailAddress,
                        Section = AttorneyType.Defendant.Key,
                        CaseId = @case.Id,
                        DefendantId = answer?.Defendants.FirstOrDefault()?.Id ?? 0,
                        AnswerId = answer?.Id ?? 0,
                        ServiceInfo = GetServiceInfo(attorney.EFileTexasServiceContactGuid, attorney.EFileTexasServiceContactEmail ?? attorney.EmailAddress, attorney.Name, serviceDetails)
                    };
                })
                .ToList();
            attorneyModels.AddRange(collection);
        }

        private void AddInterestedAttorneys(Case @case, EFilingEnvelopeModel2 model, IReadOnlyDictionary<string, ServiceContactServiceInfo> serviceDetails, List<EFilingAttorneyModel> attorneyModels)
        {
            if (@case.IsInitialFiling)
            {
                return;
            }

            var lookupByGuid = attorneyModels
                .Where(x=>!string.IsNullOrEmpty(x.EFileTexasServiceContactGuid))
                .GroupBy(x => x.EFileTexasServiceContactGuid)
                .ToDictionary(x => x.Key, x => x.First());

            var lookupByEmail = attorneyModels
                .Where(x => !string.IsNullOrEmpty(x.EFileTexasServiceContactEmail))
                .GroupBy(x => x.EFileTexasServiceContactEmail.ToLower())
                .ToDictionary(x => x.Key, x => x.First());

            var lookupResult = _mediator.LookupCaseInEFileTexas(@case);
            if (!lookupResult.Item2.IsValid || lookupResult.Item1 is null)
            {
                if (!lookupResult.Item2.ToString().Contains(LookupCaseInEfileTexas.Error_SystemUnavailableAndCaseCannotBeFiled))
                {
                    model.Alert = Alert.Warning(lookupResult.Item2.ToString(), 422);
                }
            }
            else
            {
                @case.CaseTrackingId = lookupResult.Item1.CaseTrackingGuid;
                var serviceEntities = _mediator.Send(new GetCaseServiceInformation.Request(@case)).Result;
                if (!serviceEntities.Item2.IsValid || serviceEntities.Item1 is null)
                {
                    return;
                }

                var ourAttorneyServiceContactIds = _mediator.GetAllAttorneys()
                    .Where(x => x.Active)
                    .Select(x => x.EFileTexasServiceContactGuid)
                    .Where(x => !(x is null))
                    .ToHashSet();
                var collection = serviceEntities.Item1
                    .Where(x => x.IsIndividual)
                    .Select(x=> new EFilingAttorneyModel
                    {
                        Name = (x.PersonGivenName ?? "") + " " + (x.PersonSurname ?? ""),
                        EFileTexasServiceContactEmail = x.PersonEmail,
                        EFileTexasServiceContactGuid = x.Guid,
                        Section = AttorneyType.Interested.Key,
                        ServiceInfo = GetServiceInfo(x.Guid, x.PersonEmail, x.PersonGivenName, x.PersonSurname, serviceDetails)
                    })
                    .Where(x => !ourAttorneyServiceContactIds.Contains(x.EFileTexasServiceContactGuid))
                    .Where(x=> !lookupByGuid.ContainsKey(x.EFileTexasServiceContactGuid))
                    .Where(x=> !lookupByEmail.ContainsKey(x.EFileTexasServiceContactEmail.ToLower()))
                    .ToList();
                attorneyModels.AddRange(collection);
            }
        }

        private void AddServiceOnlyServiceContacts(EFileTexasCaseFilingEnvelope envelope, IReadOnlyDictionary<string, ServiceContactServiceInfo> serviceDetails, List<EFilingAttorneyModel> attorneyModels)
        {
            var lookupByGuid = attorneyModels
                .Where(x => !string.IsNullOrEmpty(x.EFileTexasServiceContactGuid))
                .GroupBy(x => x.EFileTexasServiceContactGuid)
                .ToDictionary(x => x.Key, x => x.First());
            var lookupByEmail = attorneyModels
                .Where(x => !string.IsNullOrEmpty(x.EFileTexasServiceContactEmail))
                .GroupBy(x => x.EFileTexasServiceContactEmail.ToLower())
                .ToDictionary(x => x.Key, x => x.First());

            var serviceOnlyServiceContacts = envelope.ServiceContacts
                .Where(x => !string.IsNullOrEmpty(x.LastName) || !string.IsNullOrEmpty(x.FirstName)) // prevents historical one from appearing in this section since users couldn't add custom
                .Where(x => !string.IsNullOrEmpty(x.ServiceContactGuid) && !lookupByGuid.ContainsKey(x.ServiceContactGuid) && (string.IsNullOrEmpty(x.Email) || !lookupByEmail.ContainsKey(x.Email.ToLower())) // take it if the guid is new and the email is blank or new
                            || string.IsNullOrEmpty(x.ServiceContactGuid) && !string.IsNullOrEmpty(x.Email) && !lookupByEmail.ContainsKey(x.Email.ToLower())) // there's no guid (user added but create failed for now) and there's an email
                .Select(x => new EFilingAttorneyModel
                {
                    EnvelopeId = envelope.Id,
                    Id = x.Id,
                    EFileTexasServiceContactEmail = x.Email,
                    EFileTexasServiceContactGuid = x.ServiceContactGuid,
                    Name = ((x.FirstName ?? "") + " " + (x.LastName ?? "")).Trim(),
                    Section = AttorneyType.ServiceOnly.Key,
                    ServiceInfo = GetServiceInfo(x.ServiceContactGuid, x.Email, x.FirstName, x.LastName, serviceDetails)
                })
                .ToList();
            attorneyModels.AddRange(serviceOnlyServiceContacts);
        }

        private string GetServiceInfo(string guid, string email, string name, IReadOnlyDictionary<string, ServiceContactServiceInfo> serviceDetails)
        {
            var nameParts = ParseDefendantNameAngular.Parse(name);
            return GetServiceInfo(guid, email, nameParts.GivenName, nameParts.Surname, serviceDetails);
        }

        private string GetServiceInfo(string guid, string email, string firstName, string lastName, IReadOnlyDictionary<string, ServiceContactServiceInfo> serviceDetails)
        {
            if (!string.IsNullOrEmpty(guid) && serviceDetails.TryGetValue(guid.ToLower(), out var item1))
            {
                return GetServiceInfo(item1);
            }
            if (!string.IsNullOrEmpty(email) && serviceDetails.TryGetValue(email.ToLower(), out var item2))
            {
                return GetServiceInfo(item2);
            }

            if (!string.IsNullOrEmpty(lastName) && !string.IsNullOrEmpty(firstName) && serviceDetails.TryGetValue(firstName.ToLower()+"|"+lastName.ToLower(), out var item3))
            {
                return GetServiceInfo(item3);
            }

            return "";
        }

        private string GetServiceInfo(ServiceContactServiceInfo serviceContactServiceInfo)
        {
            if (string.IsNullOrEmpty(serviceContactServiceInfo.ServedDate))
            {
                return "";
            }

            var servedDate = serviceContactServiceInfo.ServedDate.GetDate().ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("yyyy/MM/dd hh:mm tt", CultureInfo.InvariantCulture);
            var openedDate = !serviceContactServiceInfo.IsOpened || string.IsNullOrEmpty(serviceContactServiceInfo.OpenedDate) 
                ? "" 
                : ", opened: "+ serviceContactServiceInfo.OpenedDate.GetDate().ConvertToLocalDateTimeIfTimeZoneIsUTC().ToString("yyyy/MM/dd hh:mm tt", CultureInfo.InvariantCulture);

            return "-- served: " + servedDate + openedDate;
        }


        private static bool VerifyCauseNumber(Case @case, Tuple<EFileTexasCase, Notification> caseResult, IHaveAlert model)
        {
            try
            {
                var remoteCauseNumber = new string((caseResult.Item1.CauseNumber ?? "").Where(char.IsLetterOrDigit).ToArray());
                var localCauseNumber = new string((@case.CauseNumber ?? "").Where(char.IsLetterOrDigit).ToArray());
                if (!remoteCauseNumber.TrimStart('0').Equals(localCauseNumber.TrimStart('0'), StringComparison.InvariantCultureIgnoreCase))
                {
                    aeridyAndDeveloperLogger.Warn("The court has changed the cause number of case " + @case.ControlNumber + " from " + localCauseNumber + " to " + remoteCauseNumber + ".");
                    model.Alert = Alert.Failure("The court has changed the cause number of this case from " + localCauseNumber + " to " + remoteCauseNumber + " - please notify Aeridy.");
                    return false;
                }
            }
            // ReSharper disable once EmptyGeneralCatchClause
            catch
            {
            }

            return true;
        }

        private static bool IsDisabled(EFileTexasCaseFilingEnvelope envelope, EFilingAttorneyModel attorney)
        {
            return envelope.Status != EFileTexasEnvelopeStatus.Draft || string.IsNullOrEmpty(attorney.EFileTexasServiceContactGuid) && string.IsNullOrEmpty(attorney.EFileTexasServiceContactEmail);
        }
    }
}