using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

using TexasCourtFiling.Domain.eFileTexas;

using Address = SuitSystem.Core.Domain.Address;
using Attorney = SuitSystem.Core.Service.eFileTexas.Model.Attorney;
using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class AddAttorneyToFirmServiceContactListAsync : RequestHandler<AddAttorneyToFirmServiceContactListAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public AddAttorneyToFirmServiceContactListAsync(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Notification<ResultType> Add(IAttorney attorneyRequest)
        {
            var answers = _repository
                .GetAll(new GenericDomainQuery<Answer>(x => /* NHibernate automatic !(x.Attorney is null) &&*/ x.Attorney.BarNumber == attorneyRequest.BarNumber))
                .ToList();

            var parties = _repository
                .GetAll(new GenericDomainQuery<Party>(x => /* NHibernate automatic !(x.ExternalAttorney is null) &&*/ x.ExternalAttorney.EFileTexasServiceContactGuid == attorneyRequest.BarNumber))
                .ToList();

            var serviceContactIdMatch = TryGetMostRecentDefendantOrPartyAttorneyWhoHasAServiceContactGuid(answers, parties);

            if (!(serviceContactIdMatch is null))
            {
                // we already have this attorney (by bar number) with a service guid, use it
                AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty(answers, serviceContactIdMatch);
                AssignToAllPartyAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty(parties, serviceContactIdMatch);
                return new Notification<ResultType> { Item = ResultType.Processed };
            }

            var emails = GetAllAnswerAndPartyAttorneyEmailAddresses(answers, parties);
            if (!emails.Any())
            {
                // can't add a service contact without an email address
                return new Notification<ResultType> { Item = ResultType.Processed };
            }

            var mostCommonNameMatches = TryGetNameOfMostFrequentlyOccurringAttorneyFromAnswersAndParties(answers, parties);
            if (mostCommonNameMatches is null)
            {
                return new Notification<ResultType> { Item = ResultType.Processed }; // user must have deleted or changed it it
            }

            var name = mostCommonNameMatches.Key;

            var mostCommonFirmMatches = TryGetMostFrequentlyOccurringAttorneyFirmNameFromAnswersAndParties(answers, parties);
            var firmName = "";
            if (!(mostCommonFirmMatches is null))
            {
                firmName = mostCommonFirmMatches.Key;
            }

            var addressMatch = TryGetLongestAddressFromAnswersAndParties(answers, parties);
            var address = addressMatch is null ? new Address() : addressMatch.First();
            if (string.IsNullOrEmpty(address.Street))
            {
                // can't add a service contact without a street address
                return new Notification<ResultType> { Item = ResultType.Processed };
            }

            var phoneMatch = TryGetMostFrequentlyOccurringAttorneyPhoneNumberFromAnswersAndParties(answers, parties);

            foreach (var email in emails)
            {
                var attorney = new NonMvbaAttorney
                {
                    Address = address,
                    Name = name,
                    FirmName = firmName,
                    EmailAddress = email,
                    Phone = phoneMatch is null ? new Phone() : phoneMatch.First()
                };
                var result = _mediator.Send(new CreateEFileTexasServiceContact.Request(attorney)).Result;
                if (!result.IsValid)
                {
                    return new Notification<ResultType> { Item = ResultType.Error };
                }

                AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties(answers, email, attorney);
                AssignToAllPartyAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties(parties, email, attorney);
            }

            return new Notification<ResultType> { Item = ResultType.Processed };
        }

        private void AssignToAllPartyAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties(IEnumerable<Party> parties, string email, NonMvbaAttorney source)
        {
            foreach (var party in parties
                         .Where(x => !(x.ExternalAttorney is null))
                         .Where(x => string.IsNullOrEmpty(x.ExternalAttorney.EFileTexasServiceContactGuid))
                         .Where(x => email.Equals(x.ExternalAttorney.EmailAddress, StringComparison.CurrentCultureIgnoreCase)))
            {
                // ReSharper disable once PossibleNullReferenceException
                if (party.ExternalAttorney.EFileTexasServiceContactEmail != source.EFileTexasServiceContactEmail) // changing EFileTexasServiceContactEmail
                {
                    var action = string.IsNullOrEmpty(party.ExternalAttorney.EFileTexasServiceContactEmail) && !string.IsNullOrEmpty(source.EFileTexasServiceContactEmail) ? "Adding" : string.IsNullOrEmpty(source.EFileTexasServiceContactEmail) ? "Removing" : "Changing";
                    developerLogger.Info(action+" attorney EFileTexasServiceContactEmail " + (party.ExternalAttorney.EFileTexasServiceContactEmail??"") + $" for {nameof(Party)} attorney " + party.ExternalAttorney.Name + $" in {nameof(AssignToAllPartyAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties)}, new value: " + source.EFileTexasServiceContactEmail);
                    party.ExternalAttorney.EFileTexasServiceContactEmail = source.EFileTexasServiceContactEmail;
                    party.ExternalAttorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }
                if (party.ExternalAttorney.EFileTexasServiceContactGuid != source.EFileTexasServiceContactGuid) // changing EFileTexasServiceContactGuid
                {
                    var action = string.IsNullOrEmpty(party.ExternalAttorney.EFileTexasServiceContactGuid) && !string.IsNullOrEmpty(source.EFileTexasServiceContactGuid) ? "Adding" : string.IsNullOrEmpty(source.EFileTexasServiceContactGuid) ? "Removing" : "Changing";
                    developerLogger.Info(action+" attorney EFileTexasServiceContactGuid " + (party.ExternalAttorney.EFileTexasServiceContactGuid??"") + $" for {nameof(Party)} attorney " + party.ExternalAttorney.Name + $" in {nameof(AssignToAllPartyAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties)}, new value: " + source.EFileTexasServiceContactGuid);
                    party.ExternalAttorney.EFileTexasServiceContactGuid = source.EFileTexasServiceContactGuid;
                    party.ExternalAttorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }

                _mediator.SaveToSqlServer(party);
            }
        }

        private void AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties(IEnumerable<Answer> answers, string email1, NonMvbaAttorney source)
        {
            foreach (var answer in answers)
            {
                if (answer.Attorney is null)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(answer.Attorney.EFileTexasServiceContactGuid))
                {
                    continue;
                }

                if (!email1.Equals(answer.Attorney.EmailAddress, StringComparison.CurrentCultureIgnoreCase))
                {
                    continue;
                }
                if (answer.Attorney.EFileTexasServiceContactEmail != source.EFileTexasServiceContactEmail) // changing EFileTexasServiceContactEmail
                {
                    var action = string.IsNullOrEmpty(answer.Attorney.EFileTexasServiceContactEmail) && !string.IsNullOrEmpty(source.EFileTexasServiceContactEmail) ? "Adding" : string.IsNullOrEmpty(source.EFileTexasServiceContactEmail) ? "Removing" : "Changing";
                    developerLogger.Info(action+" attorney EFileTexasServiceContactEmail " + (answer.Attorney.EFileTexasServiceContactEmail??"") + $" for {nameof(Answer)} attorney " + answer.Attorney.Name + $" in {nameof(AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties)}, new value: " + source.EFileTexasServiceContactEmail);
                    answer.Attorney.EFileTexasServiceContactEmail = source.EFileTexasServiceContactEmail;
                    answer.Attorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }
                if (answer.Attorney.EFileTexasServiceContactGuid != source.EFileTexasServiceContactGuid) // changing EFileTexasServiceContactGuid
                {
                    var action = string.IsNullOrEmpty(answer.Attorney.EFileTexasServiceContactGuid) && !string.IsNullOrEmpty(source.EFileTexasServiceContactGuid) ? "Adding" : string.IsNullOrEmpty(source.EFileTexasServiceContactGuid) ? "Removing" : "Changing";
                    developerLogger.Info(action + " attorney EFileTexasServiceContactGuid " + (answer.Attorney.EFileTexasServiceContactGuid??"") + $" for {nameof(Answer)} attorney " + answer.Attorney.Name + $" in {nameof(AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromAnswersAndParties)}, new value: " + source.EFileTexasServiceContactGuid);
                    answer.Attorney.EFileTexasServiceContactGuid = source.EFileTexasServiceContactGuid;
                    answer.Attorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }

                _mediator.SaveToSqlServer(answer);
            }
        }

        private static IGrouping<string, Phone> TryGetMostFrequentlyOccurringAttorneyPhoneNumberFromAnswersAndParties(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var phoneMatch = answers
                .Where(x => !(x.Attorney is null)).Select(x => x.Attorney.Phone)
                .Concat(parties.Where(x => !(x.ExternalAttorney is null)).Select(x => x.ExternalAttorney.Phone))
                .Where(x => !(x is null))
                .GroupBy(x => x.ToString())
                .OrderByDescending(x => x.Count())
                .FirstOrDefault();
            return phoneMatch;
        }

        private static IGrouping<string, Address> TryGetLongestAddressFromAnswersAndParties(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var addressMatch = answers
                .Where(x => !(x.Attorney is null)).Select(x => x.Attorney.Address)
                .Concat(parties.Where(x => !(x.ExternalAttorney is null)).Select(x => x.ExternalAttorney.Address))
                .Where(x => !(x is null))
                .Where(x => !string.IsNullOrEmpty(x.Street))
                .GroupBy(x => new[] { x.Street, x.City, x.State?.StateCode, x.ZipCode }.Select(y => y ?? "").Join("|"))
                .OrderByDescending(x => x.Key.Length)
                .FirstOrDefault();
            return addressMatch;
        }

        private static IGrouping<string, string> TryGetMostFrequentlyOccurringAttorneyFirmNameFromAnswersAndParties(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var mostCommonFirmMatches = answers
                .Where(x => !(x.Attorney is null)).Select(x => x.Attorney.FirmName ?? "")
                .Concat(parties.Where(x => !(x.ExternalAttorney is null)).Select(x => x.ExternalAttorney.FirmName ?? ""))
                .Where(x => !string.IsNullOrEmpty(x))
                .GroupBy(x => x)
                .OrderByDescending(x => x.Count())
                .FirstOrDefault();
            return mostCommonFirmMatches;
        }

        private static IGrouping<string, string> TryGetNameOfMostFrequentlyOccurringAttorneyFromAnswersAndParties(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var mostCommonNameMatches = answers
                .Where(x => !(x.Attorney is null)).Select(x => x.Attorney.Name ?? "")
                .Concat(parties.Where(x => !(x.ExternalAttorney is null)).Select(x => x.ExternalAttorney.Name ?? ""))
                .Where(x => !string.IsNullOrEmpty(x))
                .GroupBy(x => x)
                .OrderByDescending(x => x.Count())
                .FirstOrDefault();
            return mostCommonNameMatches;
        }

        private static List<string> GetAllAnswerAndPartyAttorneyEmailAddresses(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var emails = answers
                .Where(x => !(x.Attorney is null)).Select(x => x.Attorney.EmailAddress)
                .Concat(parties.Where(x => !(x.ExternalAttorney is null)).Select(x => x.ExternalAttorney.EmailAddress))
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();
            return emails;
        }

        private void AssignToAllPartyAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty(IEnumerable<Party> parties, AttorneyServiceContactInfo source)
        {
            foreach (var party in parties)
            {
                if (party.ExternalAttorney is null)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(party.ExternalAttorney.EFileTexasServiceContactGuid))
                {
                    continue;
                }
                if (party.ExternalAttorney.EFileTexasServiceContactEmail != source.Email) // changing EFileTexasServiceContactEmail
                {
                    var action = string.IsNullOrEmpty(party.ExternalAttorney.EFileTexasServiceContactEmail) && !string.IsNullOrEmpty(source.Email) ? "Adding" : string.IsNullOrEmpty(source.Email) ? "Removing" : "Changing";
                    developerLogger.Info(action + " attorney EFileTexasServiceContactEmail " + (party.ExternalAttorney.EFileTexasServiceContactEmail??"") + $" for {nameof(Party)} attorney " + party.ExternalAttorney.Name + $" in {nameof(AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty)}, new value: " + source.Email);
                    party.ExternalAttorney.EFileTexasServiceContactEmail = source.Email;
                    party.ExternalAttorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }
                if (party.ExternalAttorney.EFileTexasServiceContactGuid != source.Guid) // changing EFileTexasServiceContactGuid
                {
                    var action = string.IsNullOrEmpty(party.ExternalAttorney.EFileTexasServiceContactGuid) && !string.IsNullOrEmpty(source.Guid) ? "Adding" : string.IsNullOrEmpty(source.Guid) ? "Removing" : "Changing";
                    developerLogger.Info(action + " attorney EFileTexasServiceContactGuid " + (party.ExternalAttorney.EFileTexasServiceContactGuid??"") + $" for {nameof(Party)} attorney " + party.ExternalAttorney.Name + $" in {nameof(AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty)}, new value: " + source.Guid);
                    party.ExternalAttorney.EFileTexasServiceContactGuid = source.Guid;
                    party.ExternalAttorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }

                _mediator.SaveToSqlServer(party);
            }
        }

        private void AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty(IEnumerable<Answer> answers, AttorneyServiceContactInfo source)
        {
            foreach (var answer in answers)
            {
                if (answer.Attorney is null)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(answer.Attorney.EFileTexasServiceContactGuid))
                {
                    continue;
                }
                if (answer.Attorney.EFileTexasServiceContactEmail != source.Email) // changing EFileTexasServiceContactEmail
                {
                    var action = string.IsNullOrEmpty(answer.Attorney.EFileTexasServiceContactEmail) && !string.IsNullOrEmpty(source.Email) ? "Adding" : string.IsNullOrEmpty(source.Email) ? "Removing" : "Changing";
                    developerLogger.Info(action + " attorney EFileTexasServiceContactEmail " + (answer.Attorney.EFileTexasServiceContactEmail??"") + $" for {nameof(Answer)} attorney " + answer.Attorney.Name + $" in {nameof(AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty)}, new value: " + source.Email);
                    answer.Attorney.EFileTexasServiceContactEmail = source.Email;
                    answer.Attorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }
                if (answer.Attorney.EFileTexasServiceContactGuid != source.Guid) // changing EFileTexasServiceContactGuid
                {
                    var action = string.IsNullOrEmpty(answer.Attorney.EFileTexasServiceContactGuid) && !string.IsNullOrEmpty(source.Guid) ? "Adding" : string.IsNullOrEmpty(source.Guid) ? "Removing" : "Changing";
                    developerLogger.Info(action + " attorney EFileTexasServiceContactGuid " + (answer.Attorney.EFileTexasServiceContactGuid??"") + $" for {nameof(Answer)} attorney " + answer.Attorney.Name + $" in {nameof(AssignToAllAnswerAttorneysWhoHaveNoServiceContactInfoFromDefendantOrParty)}, new value: " + source.Guid);
                    answer.Attorney.EFileTexasServiceContactGuid = source.Guid;
                    answer.Attorney.EFileTexasServiceContactLastUpdated = _mediator.CurrentDateTime();
                }

                _mediator.SaveToSqlServer(answer);
            }
        }

        private static AttorneyServiceContactInfo TryGetMostRecentDefendantOrPartyAttorneyWhoHasAServiceContactGuid(IEnumerable<Answer> answers, IEnumerable<Party> parties)
        {
            var serviceContactIdMatch = answers
                .Where(x => !(x.Attorney is null))
                .Where(x => !(x.Attorney.EFileTexasServiceContactGuid is null))
                .OrderByDescending(x => x.Attorney.EFileTexasServiceContactLastUpdated)
                .Select(x => new AttorneyServiceContactInfo
                {
                    Updated = x.Attorney.EFileTexasServiceContactLastUpdated,
                    Guid = x.Attorney.EFileTexasServiceContactGuid,
                    Email = x.Attorney.EFileTexasServiceContactEmail
                })
                .Concat(parties.Where(x => !(x.ExternalAttorney is null))
                    .Where(x => !(x.ExternalAttorney.EFileTexasServiceContactGuid is null))
                    .OrderByDescending(x => x.ExternalAttorney.EFileTexasServiceContactLastUpdated)
                    .Select(x => new AttorneyServiceContactInfo
                    {
                        Updated = x.ExternalAttorney.EFileTexasServiceContactLastUpdated,
                        Guid = x.ExternalAttorney.EFileTexasServiceContactGuid,
                        Email = x.ExternalAttorney.EFileTexasServiceContactEmail
                    }))
                .OrderByDescending(x => x.Updated)
                .FirstOrDefault();
            return serviceContactIdMatch;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return Add(request.Attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(Attorney attorney)
            {
                Attorney = attorney;
            }

            public Attorney Attorney { get; }
            public MessagePriority Priority => MessagePriority.AddAttorneyToFirmServiceContactListAsync;
        }
    }
}