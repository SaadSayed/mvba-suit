using System;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class PopulateEFileTexasCodeCache : RequestHandler<PopulateEFileTexasCodeCache.Request, bool>
    {
        private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateEFileTexasCodeCache(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private bool Populate()
        {
            var cacheDirectory = _mediator.Send(new GetEFileTexasCodeCachePath.Request()).Result;
            if (EnvironmentExtensions.IsProductionServer())
            {
                eFileActivityLogger.Warn("Updating the eFileTexas code cache in " + cacheDirectory);
            }

            _mediator.Send(new GetCacheService.Request()).Result.ClearCachedFiles();
            if (_mediator.GetEFilingApi() != EFilingApi.USLegalPro)
            {
                var notifiedAeridy1 = FetchEfiletexasUsers();
                if (notifiedAeridy1.Item1 is null)
                {
                    return false;
                }
            }

            var notifiedAeridy2 = CheckCountyConfigurations();
            if (notifiedAeridy2.Item1 is null)
            {
                return false;
            }

            var notifiedAeridy3 = CheckStateCourtConfigurations();
            if (notifiedAeridy3.Item1 is null)
            {
                return false;
            }

            return true;
        }

        private Tuple<bool?,Notification> CheckStateCourtConfigurations()
        {
            var notifiedAeridy = new Tuple<bool?,Notification>(null, Notification.Empty);
            foreach (var stateCourt in _mediator.GetAllStateCourts().OrderBy(x => int.Parse(new string(x.CourtNumber.TakeWhile(char.IsDigit).ToArray()))))
            {
                notifiedAeridy = FetchStateCourtEfilingInfo(stateCourt, notifiedAeridy);
                if (notifiedAeridy.Item1 is null)
                {
                    return notifiedAeridy;
                }
            }

            return notifiedAeridy;
        }

        private Tuple<bool?,Notification> CheckCountyConfigurations()
        {
            var notifiedAeridy = new Tuple<bool?, Notification>(null, Notification.Empty);
            foreach (var county in _mediator.GetAllCounties().Where(x => !(x.EFileTexasCourt.Code is null)).OrderBy(x => x.Name))
            {
                if (_mediator.GetEFilingApi(county) == EFilingApi.USLegalPro)
                {
                    continue;
                }

                if (!RecentFilingsExistInCounty(county))
                {
                    continue;
                }

                notifiedAeridy = EnsureCountyEfilingInfoIsCached(county);
                if (notifiedAeridy.Item1 is null)
                {
                    return notifiedAeridy;
                }

                if (notifiedAeridy.Item1.Value)
                {
                    var result = _mediator.Send(new CheckEFileTexasConfiguration.Request(county.EFileTexasConfigurations, county.EFileTexasPartyTypeConfigurations, county.EFileTexasFilingCodeConfigurations, EFileTexasFilingType.Initial, county)).Result;
                    if (!result.Item2.IsValid)
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine("<b>" + county.Name + " County</b></br><ul>");
                        foreach (var badCode in result.Item1.Distinct())
                        {
                            sb.AppendFormat("<li>\t{0}\t{1}</li>{2}", badCode.Key.EscapeForHtml(), badCode.Value.EscapeForHtml(), Environment.NewLine);
                        }

                        sb.AppendLine("</ul>");
                        if (EnvironmentExtensions.IsProductionServer())
                        {
                            if (!notifiedAeridy.Item1.Value)
                            {
                                notifiedAeridy = new Tuple<bool?, Notification>(true, Notification.Empty);
                            }

                            efileErrorsLogger.Error(sb.ToString());
                        }
                    }
                }
            }

            return notifiedAeridy;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private bool RecentFilingsExistInCounty(County county)
        {
            var currentDate = _mediator.CurrentDateTime();
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<SuitCaseEFileFilingDetail, SuitCaseEFileFilingDetailsMapReduceIndex>()
                    .Where(x => x.FilingCountyId == county.Id)
                    .OrderByDescending(x=>x.DateCreated);

                var items = query.Take(1).ToList();
                if (items.Count == 0)
                {
                    return false;
                }

                var mostRecentDate = items.First().DateCreated;
                var recentFilingsExistInCounty = (currentDate - mostRecentDate).TotalDays <= 7;
                return recentFilingsExistInCounty;  // have we filed here recently?
            }
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private bool RecentFilingsExistInCourt(StateCourt court)
        {
            var currentDate = _mediator.CurrentDateTime();
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<SuitCaseEFileFilingDetail, SuitCaseEFileFilingDetailsMapReduceIndex>()
                    .Where(x => x.FilingCourtId == court.Id)
                    .OrderByDescending(x=>x.DateCreated);

                var items = query.Take(1).ToList();
                if (items.Count == 0)
                {
                    return false;
                }

                var mostRecentDate = items.First().DateCreated;
                var recentFilingsExistInCounty = (currentDate - mostRecentDate).TotalDays <= 7;
                return recentFilingsExistInCounty;  // have we filed here recently?
            }
        }

        private Tuple<bool?,Notification> FetchEfiletexasUsers()
        {
            var notifiedAeridy = new Tuple<bool, Notification>(false, Notification.Empty);
            var users = _mediator.Send(new GetAllActiveUsers.Request()).Result
                .Where(x => x.HasFieldsNeededToFileCase)
                .Where(x => !string.IsNullOrEmpty(x.EFileTexasEmail))
                .Where(x => !string.IsNullOrEmpty(x.EFileTexasPassword));
            var efilingApi = _mediator.GetEFilingApi();

            foreach (var user in users)
            {
                var result = _mediator.Send(new AuthenticateEFileTexasUser.Request(user, efilingApi)).Result;
                if (!result.Item2.IsValid)
                {
                    if (EnvironmentExtensions.IsProductionServer())
                    {
                        if (!notifiedAeridy.Item1)
                        {
                            notifiedAeridy = new Tuple<bool, Notification>(true, Notification.Empty);
                        }

                        efileErrorsLogger.Warn("Unable to authenticate user '" + user.DisplayName + "' - " + result);
                        if (result.ToString().Contains("receiving the HTTP response"))
                        {
                            // bail early
                            break;
                        }
                    }
                }
            }

            return new Tuple<bool?, Notification>(notifiedAeridy.Item1, notifiedAeridy.Item2);
        }

        private Tuple<bool?,Notification> FetchStateCourtEfilingInfo(StateCourt stateCourt, Tuple<bool?,Notification> notifiedAeridy)
        {
            _mediator.GetEFileTexasCourtList();
            var hadError = new Tuple<bool?, Notification>(false, Notification.Empty);
            var court = stateCourt;
            foreach (var county in stateCourt.Counties.Where(x => !(court.EFileTexasCourt(x)?.Code is null)))
            {
                if (_mediator.GetEFilingApi(county) == EFilingApi.USLegalPro)
                {
                    continue;
                }

                if (!RecentFilingsExistInCourt(stateCourt))
                {
                    continue;
                }

                var courtCode = stateCourt.EFileTexasCourt(county)?.Code;
                if (_mediator.Send(new EnsureCodesAreCachedForCourt.Request(courtCode, county)).Result)
                {
                    continue;
                }

                var result = _mediator.Send(new CheckEFileTexasConfiguration.Request(
                    stateCourt.EFileTexasConfigurations.Where(x => x.County == county && x.StateCourt == stateCourt).ToList(),
                    stateCourt.EFileTexasPartyTypeConfigurations.Where(x => x.County == county && x.StateCourt == stateCourt).ToList(),
                    stateCourt.EFileTexasFilingCodeConfigurations.Where(x => x.County == county && x.StateCourt == stateCourt).ToList(),
                    EFileTexasFilingType.Subsequent,
                    county)).Result;
                if (!result.Item2.IsValid)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("<b>" + county.Name + " County - " + stateCourt.GetCourtDescription() + "</b><br><ul>");
                    foreach (var badCode in result.Item1.Distinct())
                    {
                        sb.AppendFormat("<li>\t{0}\t{1}</li>{2}", badCode.Key.EscapeForHtml(), badCode.Value.EscapeForHtml(), Environment.NewLine);
                    }

                    sb.AppendLine("</ul>");
                    if (EnvironmentExtensions.IsProductionServer())
                    {
                        if (!(notifiedAeridy.Item1 is null) && !notifiedAeridy.Item1.Value)
                        {
                            hadError = new Tuple<bool?, Notification>(true, Notification.Empty);
                        }

                        efileErrorsLogger.Error(sb.ToString());
                        if (result.ToString().Contains("receiving the HTTP response"))
                        {
                            // bail early and reset
                            return new Tuple<bool?,Notification>(null, Notification.Empty);
                        }
                    }
                }
            }

            return hadError;
        }

        private Tuple<bool?,Notification> EnsureCountyEfilingInfoIsCached(County county)
        {
            var courtCode = county.EFileTexasCourt.Code;
            if (_mediator.Send(new EnsureCodesAreCachedForCourt.Request(courtCode, county)).Result)
            {
                return new Tuple<bool?,Notification>(null, Notification.Empty);
            }

            return new Tuple<bool?, Notification>(true, Notification.Empty);
        }

        protected override bool Handle(Request request)
        {
            return Populate();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
        }
    }
}