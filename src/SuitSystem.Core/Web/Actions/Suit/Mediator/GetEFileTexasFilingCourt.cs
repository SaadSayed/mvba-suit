using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingCourt : RequestHandler<GetEFileTexasFilingCourt.Request, Tuple<EFileTexasConfiguration, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly CacheService _cacheService;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilingCourt(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
            _cacheService = mediator.GetCacheService();
        }

        private Tuple<EFileTexasConfiguration, Notification> Get(Case @case)
        {
            if (@case.IsInitialFiling)
            {
                if (!(@case.FilingCounty is null))
                {
                    return new Tuple<EFileTexasConfiguration, Notification>(@case.FilingCounty.EFileTexasCourt, Notification.Empty);
                }

                return new Tuple<EFileTexasConfiguration, Notification>(null, Notification.WarningFor("Please set the Filing County and/or Filing Court for this Case."));
            }
            
            var lookupResult = _mediator.GetCaseFromEFileTexas(@case);
            if (!lookupResult.Item2.IsValid || lookupResult.Item1 is null)
            {
                // var notification = new Tuple<EFileTexasConfiguration, Notification>(null, lookupResult.Item2);
                // if (!(@case.FilingCourt is null) && lookupResult.Item2.ErrorsAndWarnings.Contains("you may continue"))
                // {
                //     notification = new Tuple<EFileTexasConfiguration, Notification>(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty), lookupResult.Item2);
                // }

                return new Tuple<EFileTexasConfiguration, Notification>(null, lookupResult.Item2);
            }

            try
            {
                efileErrorsLogger.Info("lookupResult.IsValid: "+ lookupResult.Item2.IsValid);
                efileErrorsLogger.Info("lookupResult.ErrorsAndWarnings == EFileTexasCachedInfoCommon.YouMayStillFileMessage: "+ (lookupResult.Item2.ErrorsAndWarnings == EFileTexasCachedInfoCommon.YouMayStillFileMessage ? "true" : lookupResult.Item2.ErrorsAndWarnings));
                efileErrorsLogger.Info("!(lookupResult.Item is null) " + !(lookupResult.Item1 is null));
                if ((lookupResult.Item2.IsValid || lookupResult.Item2.ErrorsAndWarnings == EFileTexasCachedInfoCommon.YouMayStillFileMessage) &&
                    !(lookupResult.Item1 is null))
                {
                    var remoteCourtCode = lookupResult.Item1.CourtCode;
                    // ReSharper disable once PossibleNullReferenceException
                    var localCourtCode = @case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code;
                    efileErrorsLogger.Info(localCourtCode+" != "+remoteCourtCode + ": " + (localCourtCode != remoteCourtCode));
                    if (localCourtCode != remoteCourtCode)
                    {
                        {
                            // check for zero court
                            var configuration = _repository.GetAll(new GetStateCourtsByCountyQuery(@case.FilingCounty))
                                .Select(x => _repository.TryGet(new GetEFileTexasConfigurationByCountyAndStateCourtAndConfigurationType(@case.FilingCounty, x, EFileTexasConfigurationType.Court)))
                                .Where(x => !(x is null))
                                .FirstOrDefault(x => x.Code == remoteCourtCode);
                            if (!(configuration is null))
                            {
                                const string messageText2 = "eFileTexas has {0} in {1} but iMPACT has {2} - will use court {3}";
                                var logMessage = string.Format(messageText2, @case.ControlNumber, remoteCourtCode, localCourtCode, configuration.StateCourt?.CourtNumber);
                                efileErrorsLogger.Info(logMessage);

                                return new Tuple<EFileTexasConfiguration, Notification>(configuration, lookupResult.Item2); // pass lookup result to preserve the "You may still file on this case..." message, if any
                            }
                        }

                        var remoteCourtName = remoteCourtCode;
                        var localCourtName = localCourtCode;
                        var remoteMatch = _repository.GetAll(new GetEFileTexasConfigurationByConfigurationTypeAndCode(EFileTexasConfigurationType.Court, remoteCourtCode)).FirstOrDefault();
                        var undefined = true;
                        if (!(remoteMatch is null))
                        {
                            remoteCourtName = remoteMatch.Name;
                            undefined = false;
                        }

                        var localMatch = _repository.GetAll(new GetEFileTexasConfigurationByConfigurationTypeAndCode(EFileTexasConfigurationType.Court, localCourtCode)).FirstOrDefault();
                        if (!(localMatch is null))
                        {
                            localCourtName = localMatch.Name;
                        }

                        var sourceSuffix = _mediator.GetEFilingApi().SourceSuffix;
                        var fileName = "case_different_court_" + @case.ControlNumber + sourceSuffix;
                        if (!_cacheService.Exists(fileName))
                        {
                            var logMessage = undefined
                                ? $"eFileTexas has {@case.GetCaseNumber()} in {remoteCourtCode} but codes for that court are not defined in iMPACT @aeridy"
                                : $"eFileTexas has {@case.GetCaseNumber()} in {remoteCourtCode} but iMPACT has {localCourtCode} and there is no zero court defined @aeridy";
                            efileErrorsLogger.Warn(logMessage);
                            _cacheService.GetOrUpdate(fileName, () => logMessage, (filePath, item) => _mediator.WriteFile(filePath, logMessage), filePath => "");
                        }

                        const string messageText = "eFileTexas has {0} in {1} but iMPACT has {2} {3}";
                        return new Tuple<EFileTexasConfiguration, Notification>(null, Notification.ErrorFor(messageText, "this case", remoteCourtName, localCourtName, "- correct filing court first."));
                    }
                }
            }

            // ReSharper disable once EmptyGeneralCatchClause
            catch
            {
            }

            if (!(@case.FilingCourt is null))
            {
                return new Tuple<EFileTexasConfiguration, Notification>(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty), lookupResult.Item2);
            }

            return new Tuple<EFileTexasConfiguration,Notification>(null, Notification.WarningFor("Please set the Filing County and/or Filing Court for this Case."));
        }

        protected override Tuple<EFileTexasConfiguration, Notification> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<EFileTexasConfiguration, Notification>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}