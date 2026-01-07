using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class LookupCaseInEfileTexas : RequestHandler<LookupCaseInEfileTexas.Request, Tuple<EFileTexasCase, Notification>>
    {
        public const string Error_SystemUnavailableAndCaseCannotBeFiled = "The clerk's system is unavailable. It is not possible to file at this time.";
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Warning_SystemUnavailableButCaseCanBeFile = "The clerk's system is unavailable. Case details may be out of date. You may still submit a filing, but it will not be processed until their system is available.";

        private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);
        private static readonly ILog eFileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
        private readonly IEFileTexasCachedInfoCommon _common;
        private readonly IEFMClient _efmClient;

        private readonly IMediator _mediator;
        private readonly IUsLegalProClient _usLegalProClient;

        [System.Diagnostics.DebuggerStepThrough]
        public LookupCaseInEfileTexas(
            IMediator mediator,
            IEFileTexasCachedInfoCommon common,
            IEFMClient efmClient,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _common = common;
            _efmClient = efmClient;
            _usLegalProClient = usLegalProClient;
        }

        [NotNull]
        private CaseListRequest CreateGetCaseListMessage([NotNull] Case @case, bool removePunctuationForCauseNumberSearch, IHaveUserCredentials userCredentials, EFilingApi efilingApi)
        {
            var caseListRequest = new CaseListRequest
            {
                CauseNumber = removePunctuationForCauseNumberSearch && !(@case.CauseNumber is null)
                    ? new string(@case.CauseNumber.Where(char.IsLetterOrDigit).ToArray())
                    : @case.CauseNumber
            };

            if (efilingApi == EFilingApi.EFileTexas)
            {
                // ReSharper disable once PossibleNullReferenceException
                var policy = _mediator.GetCourtPolicy(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code);
                if (policy.Item2.IsValid)
                {
                    _common.AddHeader(caseListRequest, @case, policy.Item1, userCredentials);
                }
            }
            else
            {
                _common.AddHeader(caseListRequest, @case, null, userCredentials);
            }

            return caseListRequest;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        [NotNull]
        private static Tuple<bool, Notification> HandleCaseLookupResponse([NotNull] CaseListResponse response, [NotNull] string caseControlNumber)
        {
            var result = new Notification<bool>();
            if (response.Errors?.Any(x =>
                {
                    var errorCode = x.ErrorCode;
                    return errorCode != "0" &&
                           errorCode != "136"; // "No cases found, you may still file into case not listed." non-integrated court
                }) == true)
            {
                var errorTexts = response.Errors
                    .Where(x => x.ErrorCode != "136")
                    .Select(x => x.ErrorText)
                    .Distinct();
                var messageText = string.Join(Environment.NewLine, errorTexts);
                if (response.Errors.Any(x => x.ErrorCode == "-11")) // C:\projects\TexasCourtFiling\specifications\Artifacts\Artifacts\Sample Messages\Configuration\System Codes\ErrorCodes.xml
                {
                    messageText = Error_SystemUnavailableAndCaseCannotBeFiled;
                }
                else if (response.Errors.Any(x => x.ErrorCode == "-10"))
                {
                    messageText = Warning_SystemUnavailableButCaseCanBeFile;
                }

                result.Add(Notification.ErrorFor("Case lookup failed because:\n{0}", messageText));

                eFileErrorsLogger.Warn(caseControlNumber + " - " + result);
                return new Tuple<bool, Notification>(false, result);
            }

            return new Tuple<bool, Notification>(true, result);
        }

        [NotNull]
        private static Tuple<EFileTexasCase, Notification> UpdateCaseTrackingId([NotNull] Case @case, [CanBeNull] EFileTexasCase response)
        {
            var result = new Tuple<EFileTexasCase, Notification>(response, Notification.Empty);

            if (string.IsNullOrEmpty(@case.CaseTrackingId) && result.Item2.IsValid && !(result.Item1 is null))
                @case.CaseTrackingId = result.Item1.CaseTrackingGuid;
            return result;
        }

        public static void UpdateParticipantGuids([NotNull] Case @case, [NotNull] EFileTexasCase response)
        {
            if (!(response.Participants is null))
            {
                var caseParticipants = response.Participants;
                foreach (var party in @case.Parties)
                {
                    party.EFileTexasGuid = null; // reset first
                }

                var matchingParties = ParticipantTools.MatchSuitPartiesToEFilingCaseParticipants(caseParticipants, @case);
                foreach (var (party, caseParticipant) in matchingParties)
                {
                    party.EFileTexasGuid = caseParticipant.Guid;
                }
            }
        }

        private void WriteToDisk(string filePath, Tuple<EFileTexasCase, Notification> item)
        {
            if (!item.Item2.IsValid)
            {
                if (item.ToString().Contains("Exception"))
                    return;
                _common.SaveErrorMessages(item.Item2, filePath);
                _mediator.WriteFile(filePath, "error");
                return;
            }

            if (!(item.Item1 is null))
                JsonReaderWriter.SerializeToFile(item.Item1, filePath);
            else
                _mediator.WriteFile(filePath, "null");
        }

        private Tuple<EFileTexasCase, Notification> Fetch(Case @case, EFilingApi efilingApi)
        {
            var isIntegratedCourt = _mediator.Send(new GetIsIntegratedCourt.Request(@case)).Result;
            var authenticationResponse = _mediator.AuthenticateEFileTexasUser(_common.ServiceUserEmail, _common.ServiceUserPassword, "looking up Case " + @case.ControlNumber+" in EFileTexas", efilingApi);
            if (!authenticationResponse.Item2.IsValid)
            {
                return new Tuple<EFileTexasCase, Notification>(null, authenticationResponse.Item2);
            }
            var userCredentials = authenticationResponse.Item1;

            CaseListResponse response;
            // ReSharper disable once PossibleNullReferenceException
            var removePunctuationForCauseNumberSearch = @case.IsInitialFiling && @case.FilingCounty.RemovePunctuationForCauseNumberSearch;
            string causeNumberTried;
            try
            {
                var caseListRequest = CreateGetCaseListMessage(@case, removePunctuationForCauseNumberSearch, userCredentials, efilingApi);
                causeNumberTried = caseListRequest.CauseNumber;
                response = efilingApi == EFilingApi.EFileTexas 
                    ? _efmClient.GetCaseList(caseListRequest)
                    : _usLegalProClient.GetCaseList(caseListRequest);
                var filePath = _common.CacheService.CreateCachedFilePath("caselist_" + @case.ControlNumber + "_" + GetValidFileName.CleanFileName(caseListRequest.CauseNumber) + ".1.original." + (isIntegratedCourt.Item1 ? "integrated" : "not-integrated") + "." + (!(response.Cases is null) && response.Cases.Count > 0 ? "found" : "not-found") + "." + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".txt");
                JsonReaderWriter.SerializeToFile(response, filePath);
                if (!(response.Cases is null) && response.Cases.Count > 0)
                {
                    foreach (var eFileTexasCase in response.Cases)
                    {
                        eFileTexasCase.MessageReceived = response.MessageReceived;
                        eFileTexasCase.MessageSent = response.MessageSent;
                    }
                }
            }
            catch (Exception exception)
            {
                var reportException = _common.ReportException<EFileTexasCase>("get case list for " + @case.ControlNumber, exception);
                return new Tuple<EFileTexasCase, Notification>(null, reportException);
            }

            var notification = HandleCaseLookupResponse(response, @case.ControlNumber);
            if (!notification.Item2.IsValid && (response.Cases is null || response.Cases.Count == 0))
                return new Tuple<EFileTexasCase, Notification>(null, notification.Item2);

            var rawCases = response.Cases is null ? new List<EFileTexasCase>() : response.Cases.ToList();
            var cases = GetMatchingCases(removePunctuationForCauseNumberSearch, response);
            {
                var caseListRequest = CreateGetCaseListMessage(@case, !removePunctuationForCauseNumberSearch, userCredentials, efilingApi);
                if (causeNumberTried != caseListRequest.CauseNumber)
                {
                    try
                    {
                        response = efilingApi == EFilingApi.EFileTexas
                            ? _efmClient.GetCaseList(caseListRequest)
                            : _usLegalProClient.GetCaseList(caseListRequest);
                        var filePath = _common.CacheService.CreateCachedFilePath("caselist_" + @case.ControlNumber + "_" + GetValidFileName.CleanFileName(caseListRequest.CauseNumber) + ".2.original." + (isIntegratedCourt.Item1 ? "integrated" : "not-integrated") + "." + (!(response.Cases is null) && response.Cases.Count > 0 ? "found" : "not-found") + "." + _mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".txt");
                        JsonReaderWriter.SerializeToFile(response, filePath);
                        if (!(response.Cases is null) && response.Cases.Count > 0)
                        {
                            foreach (var eFileTexasCase in response.Cases)
                            {
                                eFileTexasCase.MessageReceived = response.MessageReceived;
                                eFileTexasCase.MessageSent = response.MessageSent;
                            }
                        }
                    }
                    catch (Exception exception)
                    {
                        var reportException = _common.ReportException<EFileTexasCase>("get case list for " + @case.ControlNumber, exception);
                        return new Tuple<EFileTexasCase, Notification>(null, reportException);
                    }

                    notification = HandleCaseLookupResponse(response, @case.ControlNumber);
                    if (!notification.Item2.IsValid)
                    {
                        if (!cases.Any())
                        {
                            // only fail if we received an error and didn't get any cases from the first attempt
                            return new Tuple<EFileTexasCase, Notification>(null, notification.Item2);
                        }
                    }
                    else
                    {
                        if (!(response.Cases is null))
                        {
                            var existingCaseGuids = rawCases.Select(x => x.CaseTrackingGuid).ToHashSet();
                            rawCases.AddRange(response.Cases.Where(x => !existingCaseGuids.Contains(x.CaseTrackingGuid)));
                            var additionalCases = GetMatchingCases(!removePunctuationForCauseNumberSearch, response);
                            cases.AddRange(additionalCases);
                        }
                    }
                }
            }

            if (!rawCases.Any())
            {
                if (isIntegratedCourt.Item1)
                {
                    return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("Case not found in the eFiling system. Verify the cause number is entered correctly before contacting an administrator for assistance with this filing."));
                }

                return new Tuple<EFileTexasCase, Notification>(null, Notification.WarningFor("Case not found in the eFiling system. If you are certain the cause number is correct, you may continue."));
            }
           
            // ReSharper disable once ConstantNullCoalescingCondition
            var causeNumber = new string((@case.CauseNumber ?? "").Where(char.IsLetterOrDigit).ToArray());
            var matches = rawCases
                .Where(x =>
                {
                    var remoteCauseNumber = new string((x.CauseNumber ?? "").Where(char.IsLetterOrDigit).ToArray());
                    return causeNumber.Equals(remoteCauseNumber, StringComparison.InvariantCultureIgnoreCase);
                })
                .ToArray();

            if (!matches.Any())
            {
                // compare only letters and numbers, case-insensitive
                var defendantStyling = @case.DefendantStyling is null ? "" : new string(@case.DefendantStyling.Where(char.IsLetterOrDigit).ToArray());
                var plaintiffStyling = @case.PlaintiffStyling is null ? "" : new string(@case.PlaintiffStyling.Where(char.IsLetterOrDigit).ToArray());

                matches = cases
                    .Where(x =>
                    {
                        var remoteCaseTitleText = GetRemoteCaseTitleText(@case, x);
                        var caseTitleText = new string((remoteCaseTitleText ?? "").Where(char.IsLetterOrDigit).ToArray());
                        return caseTitleText.IndexOf(defendantStyling, StringComparison.InvariantCultureIgnoreCase) != -1 || caseTitleText.IndexOf(plaintiffStyling, StringComparison.InvariantCultureIgnoreCase) != -1;
                    })
                    .ToArray();
            }

            if (!matches.Any() || matches.Length > 1)
            {
                var caseTitleText = @case.DefendantStyling is null ? "" : new string(@case.DefendantStyling.Where(char.IsLetterOrDigit).ToArray());
                var matchCounts = rawCases
                    .Select(x =>
                    {
                        var remoteCaseTitleText = new string((GetRemoteCaseTitleText(@case, x) ?? "").Where(char.IsLetterOrDigit).ToArray());
                        var chMatchCount = caseTitleText.ToLower()
                            .Synchronize(remoteCaseTitleText.ToLower(), y => y, (y, z) => Equals(y, z))
                            .Count(y => y.Status == SynchronizationStatus.Unchanged);
                        return new
                        {
                            PercentMatch = Numeric.IntegerPercentage(chMatchCount, caseTitleText.Length),
                            Item = x,
                            RemoteCaseTitleText = remoteCaseTitleText
                        };
                    })
                    .ToArray();

                var filtered = matchCounts
                    .Where(x => x.PercentMatch >= 90) // 90 percent of characters are same and same count of each
                    .OrderByDescending(x => x.PercentMatch)
                    .Select(x => x.Item)
                    .ToArray();

                if (filtered.Length == 1)
                {
                    var matchText = string.Join("<br>", matchCounts.Select(x => (x.Item == filtered[0] ? "<b>" : "") + x.RemoteCaseTitleText + (x.Item == filtered[0] ? "</b>" : "") + " <b>" + x.PercentMatch + "%</b>").ToArray());
                    eFileActivityLogger.Info("Found match for case with cause number " + @case.CauseNumber + ":<br>" + caseTitleText + "<br>" + matchText);
                    matches = filtered;
                }
                else if (filtered.Length > 1)
                {
                    var matchText = string.Join("<br>", matchCounts.Select(x => x.RemoteCaseTitleText + " <b>" + x.PercentMatch + "%</b>").ToArray());
                    eFileActivityLogger.Info("Failed to find a unique match for cause number " + @case.CauseNumber + ", picking one:<br>" + caseTitleText + "<br>" + matchText);
                    matches = filtered;
                }
            }

            if (!matches.Any())
            {
                var received = string.Join(", ", rawCases.Select(x => x.CauseNumber + " " + x.CaseTitle));
                if (cases.Any())
                {
                    var messageText = "Received multiple cases with cause number " + @case.CauseNumber + " but couldn't match any. Search returned: " + string.Join(", ", rawCases.Select(x => x.CaseTitle));
                    eFileActivityLogger.Info(messageText);
                }

                return new Tuple<EFileTexasCase, Notification>(null, Notification.ErrorFor("Could not distinguish multiple cases with cause number " + @case.CauseNumber + " and matching styling" + (@case.FilingCourt is null ? "" : " in the " + @case.FilingCourt.CourtNumber + " court") + ". Search returned: " + received));
            }

            if (matches.Any())
                UpdateParticipantGuids(@case, matches.First());

            return UpdateCaseTrackingId(@case, matches.FirstOrDefault());

            List<EFileTexasCase> GetMatchingCases(bool removedPunctuationForCauseNumberSearch, CaseListResponse caseListResponse)
            {
                var caseCategoryCode = @case.FilingCounty?.EFileTexasCaseCategory.Code;
                var matchingCases = caseListResponse.Cases is null
                    ? new List<EFileTexasCase>()
                    : caseListResponse.Cases
                        .Where(x => caseCategoryCode is null || x.CaseCategoryCode == caseCategoryCode)
                        .Where(x => removedPunctuationForCauseNumberSearch || x.CauseNumber == @case.CauseNumber)
                        .ToList();
                return matchingCases;
            }
        }

        private string GetRemoteCaseTitleText([NotNull] Case @case, [NotNull] EFileTexasCase eFileTexasCase)
        {
            var remoteCaseTitleText = eFileTexasCase.CaseTitle;
            if (string.IsNullOrEmpty(remoteCaseTitleText) && !string.IsNullOrEmpty(eFileTexasCase.CaseTrackingGuid))
            {
                var result = _mediator.Send(new TryGetCaseFromEFileTexas.Request(@case, eFileTexasCase.CaseTrackingGuid)).Result;
                if (result.Item2.IsValid && !(result.Item1 is null))
                {
                    if (result.Item2.IsValid)
                        remoteCaseTitleText = result.Item1.CaseTitle;
                    if (!string.IsNullOrEmpty(remoteCaseTitleText))
                    {
                        remoteCaseTitleText = remoteCaseTitleText.PrepareParticipantNameForCaseTitle();
                    }
                    else
                    {
                        // get the participant names
                        var allParticipants = result.Item1.Participants ?? Array.Empty<CaseParticipant>();
                        var participants = allParticipants
                            .Where(y => !y.IsIndividual)
                            .Select(y => y.OrganizationName.PrepareParticipantNameForCaseTitle())
                            .Concat(
                                allParticipants
                                    .Where(y => y.IsIndividual)
                                    .Select(y => y.PersonFullNameSpecified
                                        ? y.PersonFullName ?? ""
                                        : (y.PersonGivenNameSpecified ? y.PersonGivenName ?? "" : "")
                                          + (y.PersonMiddleNameSpecified ? y.PersonMiddleName ?? "" : "")
                                          + (y.PersonSurnameSpecified ? y.PersonSurname ?? "" : ""))
                            )
                            .ToArray();

                        remoteCaseTitleText = string.Join(" ", participants);
                    }
                }
            }

            return remoteCaseTitleText;
        }

        private Tuple<EFileTexasCase, Notification> ReadFromDisk(string filePath, Case @case)
        {
            if (_mediator.FileExists(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix))
            {
                var notification = _common.LoadErrorMessages<EFileTexasCase>(filePath);
                return new Tuple<EFileTexasCase, Notification>(notification.Item, notification);
            }

            EFileTexasCase response;
            try
            {
                response = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<EFileTexasCase>(filePath);
            }
            catch
            {
                response = null;
                _mediator.DeleteFile(filePath);
            }

            return UpdateCaseTrackingId(@case, response);
        }

        protected override Tuple<EFileTexasCase, Notification> Handle(Request request)
        {
            var @case = request.Case;
            if (@case.FilingCourt is null)
                return new Tuple<EFileTexasCase, Notification>(null, Notification.WarningFor("Please set the Filing Court for this Case."));
            if (!@case.FilingCourt.EFileTexasConfigurations.Any() || string.IsNullOrEmpty(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code))
                return new Tuple<EFileTexasCase, Notification>(null, Notification.WarningFor("The Filing Court associated with this Case has not been linked to an eFiling Court."));
            if (@case.CauseNumber is null)
                return new Tuple<EFileTexasCase, Notification>(null, Notification.WarningFor("Please set the Cause Number for this Case."));

            var efilingApi = _mediator.GetEFilingApi();
            var authenticationResponse = _mediator.AuthenticateEFileTexasUser(_common.ServiceUserEmail, _common.ServiceUserPassword, "looking up Case " + @case.ControlNumber, efilingApi);
            if (!authenticationResponse.Item2.IsValid)
                return new Tuple<EFileTexasCase, Notification>(null, authenticationResponse.Item2);

            return _common.CacheService.GetOrUpdate(CachedEfiletexasCaseFileType.CaseList.GetFileName(@case) + efilingApi.SourceSuffix,
                () => Fetch(@case, efilingApi),
                WriteToDisk,
                filePath => ReadFromDisk(filePath, @case), 
                retryErrors:true);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<EFileTexasCase, Notification>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}