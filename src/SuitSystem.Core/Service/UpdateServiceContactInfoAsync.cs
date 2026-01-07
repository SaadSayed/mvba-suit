using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using NameParsing;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

using TexasCourtFiling.Domain.eFileTexas;

using Attorney = SuitSystem.Core.Service.eFileTexas.Model.Attorney;
using IEnumerableTExtensions = System.Collections.Generic.IEnumerableTExtensions;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class UpdateServiceContactInfoAsync : RequestHandler<UpdateServiceContactInfoAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateServiceContactInfoAsync(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Notification<ResultType> Update(IAttorney attorneyRequest)
        {
            var answers = _repository
                .GetAll(new GenericDomainQuery<Answer>(x => /* NHibernate automatic !(x.Attorney is null) &&*/ x.Attorney.EFileTexasServiceContactGuid == attorneyRequest.ServiceContactGuid))
                .Where(x => !string.IsNullOrEmpty(x.Case.ControlNumber)) // touch something innocuous on the case to force NHibernate to load it
                .ToList();

            var parties = _repository
                .GetAll(new GenericDomainQuery<Party>(x => /* NHibernate automatic !(x.ExternalAttorney is null) &&*/ x.ExternalAttorney.EFileTexasServiceContactGuid == attorneyRequest.ServiceContactGuid))
                .Where(x => !string.IsNullOrEmpty(x.Case.ControlNumber)) // touch something on the case to force NHibernate to load it
                .ToList();

            var names = GetAllAnswerAndPartyAttorneyNames(answers, parties);

            var matchResult = FindAttorneyWithMatchingServiceContactGuid(attorneyRequest, names, out var match);
            if (!matchResult.IsValid)
                return matchResult;

            var barNumber = TryGetMostFrequentlyOccurringAttorneyBarNumberFromAnswersAndParties(answers, parties);

            var now = _mediator.CurrentDateTime();

            UpdateMatchingAttorneyInAllAnswers(answers, now, match, barNumber);
            UpdateMatchingAttorneyInAllParties(parties, now, match, barNumber);
            return new Notification<ResultType> { Item = ResultType.Processed };
        }

        private void UpdateMatchingAttorneyInAllParties(IEnumerable<Party> parties, DateTime now, IServiceContact source, string barNumber)
        {
            var partiedWithAttorneysToUpdate = parties
                .Where(x => !x.Case.Inactive)
                .Where(x => !(x.ExternalAttorney is null))
                .Where(x => x.ExternalAttorney.EFileTexasServiceContactLastUpdated is null || (now - x.ExternalAttorney.EFileTexasServiceContactLastUpdated.Value).TotalDays > 1)
                .ToList();
            foreach (var party in partiedWithAttorneysToUpdate)
            {
                if (!(source is null))
                {
                    // found it, update the email and date updated
                    // ReSharper disable once PossibleNullReferenceException
                    if (party.ExternalAttorney.EFileTexasServiceContactEmail != source.Email) // changing EFileTexasServiceContactEmail
                    {
                        var action = string.IsNullOrEmpty(party.ExternalAttorney.EFileTexasServiceContactEmail) && !string.IsNullOrEmpty(source.Email) ? "Adding" : string.IsNullOrEmpty(source.Email) ? "Removing" : "Changing";
                        developerLogger.Info(action + " attorney EFileTexasServiceContactEmail " + (party.ExternalAttorney.EFileTexasServiceContactEmail??"") + $" for {nameof(Party)} attorney " + party.ExternalAttorney.Name + $" in {nameof(UpdateMatchingAttorneyInAllParties)}, new value: " + (source.Email ?? "Yes"));
                        party.ExternalAttorney.EFileTexasServiceContactEmail = source.Email ?? "Yes";
                        party.ExternalAttorney.EFileTexasServiceContactLastUpdated = now;
                    }
                }

                // fix missing/bad bar number
                // ReSharper disable once PossibleNullReferenceException
                if (!(barNumber is null) && party.ExternalAttorney.BarNumber != barNumber)
                {
                    if (party.ExternalAttorney.BarNumber.IsNullOrEmpty(true) ||
                        !party.ExternalAttorney.BarNumber.All(char.IsDigit))
                    {
                        var action = string.IsNullOrEmpty(party.ExternalAttorney.BarNumber) ? "Adding" : "Changing";
                        developerLogger.Info(action + " attorney BarNumber " + (party.ExternalAttorney.BarNumber ?? "") + $" for {nameof(Party)} attorney " + party.ExternalAttorney.Name + $" in {nameof(UpdateMatchingAttorneyInAllParties)}, new value: " + barNumber);

                        party.ExternalAttorney.BarNumber = barNumber;
                    }
                }

                _mediator.SaveToSqlServer(party);
            }
        }

        private void UpdateMatchingAttorneyInAllAnswers(IEnumerable<Answer> answers, DateTime now, IServiceContact source, string barNumber)
        {
            var answersWithAttorneysToUpdate = answers
                .Where(x => !x.Case.Inactive)
                .Where(x => !(x.Attorney is null) && (x.Attorney.EFileTexasServiceContactLastUpdated is null || (now - x.Attorney.EFileTexasServiceContactLastUpdated.Value).TotalDays > 1))
                .ToList();
            foreach (var answer in answersWithAttorneysToUpdate)
            {
                if (answer.Attorney is null)
                {
                    continue;
                }
                if (!(source is null))
                {
                    // found it, update the email and date updated
                    if (answer.Attorney.EFileTexasServiceContactEmail != source.Email) // changing EFileTexasServiceContactEmail
                    {
                        var action = string.IsNullOrEmpty(answer.Attorney.EFileTexasServiceContactEmail) && !string.IsNullOrEmpty(source.Email) ? "Adding" : string.IsNullOrEmpty(source.Email) ? "Removing" : "Changing";
                        developerLogger.Info(action + " attorney EFileTexasServiceContactEmail " + (answer.Attorney.EFileTexasServiceContactEmail??"") + $" for {nameof(Answer)} attorney " + answer.Attorney.Name + $" in {nameof(UpdateMatchingAttorneyInAllAnswers)}, new value: " + (source.Email ?? "Yes"));
                        answer.Attorney.EFileTexasServiceContactEmail = source.Email ?? "Yes";
                        answer.Attorney.EFileTexasServiceContactLastUpdated = now;
                    }
                }

                // fix missing/bad bar number
                if (!(barNumber is null) && answer.Attorney.BarNumber != barNumber)
                {
                    if (string.IsNullOrEmpty(answer.Attorney.BarNumber) ||
                        !answer.Attorney.BarNumber.All(char.IsDigit))
                    {
                        var action = string.IsNullOrEmpty(answer.Attorney.BarNumber) ? "Adding" : "Changing";
                        developerLogger.Info(action + " attorney BarNumber " + (answer.Attorney.BarNumber ??"") + $" for {nameof(Party)} attorney " + answer.Attorney.Name + $" in {nameof(UpdateMatchingAttorneyInAllAnswers)}, new value: " + barNumber);

                        answer.Attorney.BarNumber = barNumber;
                    }
                }

                _mediator.SaveToSqlServer(answer);
            }
        }

        private Notification<ResultType> FindAttorneyWithMatchingServiceContactGuid(IAttorney attorneyRequest, IEnumerable<string> names, out IServiceContact match)
        {
            match = null;
            foreach (var name in names)
            {
                NameParts attorneyName;
                try
                {
                    attorneyName = name.Replace('(', ' ').Replace(')', ' ').ParseName();
                }
                catch
                {
                    continue;
                }

                var lookupResults = _mediator.Send(new LookupEFileTexasServiceContacts.Request(attorneyName.GivenName, attorneyName.Surname, null, null)).Result;
                if (!lookupResults.Item2.IsValid)
                {
                    var notification = new Notification<ResultType> { Item = ResultType.Error };
                    notification.Add(lookupResults.Item2);
                    return notification;
                }

                if (lookupResults.Item1 is null)
                {
                    continue;
                }

                match = lookupResults.Item1
                    .FirstOrDefault(x => x.ServiceContactID.Equals(attorneyRequest.ServiceContactGuid, StringComparison.CurrentCultureIgnoreCase));
                if (match is null)
                {
                    continue;
                }

                break; // found it
            }

            return new Notification<ResultType> { Item = ResultType.Processed };
        }

        private static string TryGetMostFrequentlyOccurringAttorneyBarNumberFromAnswersAndParties(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var barNumber = answers.Where(x => !(x.Attorney is null)).Select(x => x.Attorney.BarNumber)
                .Concat(parties.Where(x => !(x.ExternalAttorney is null)).Select(x => x.ExternalAttorney.BarNumber))
                .Where(x => !IEnumerableTExtensions.IsNullOrEmpty(x))
                .Where(x => x.All(char.IsDigit))
                .GroupBy(x => x)
                .OrderByDescending(x => x.Count())
                .Select(x => x.Key)
                .FirstOrDefault();
            return barNumber;
        }

        private static IEnumerable<string> GetAllAnswerAndPartyAttorneyNames(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var names = answers
                .Where(x => !(x.Attorney is null)).Select(x => x.Attorney.Name ?? "")
                .Concat(parties.Where(x => !(x.ExternalAttorney is null)).Select(x => x.ExternalAttorney.Name ?? ""))
                .Distinct()
                .Where(x => x.Length > 0)
                .ToList();
            return names;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return Update(request.Attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(Attorney attorney)
            {
                Attorney = attorney;
            }

            public Attorney Attorney { get; }

            public MessagePriority Priority => MessagePriority.UpdateServiceContactInfoAsync;
        }
    }
}