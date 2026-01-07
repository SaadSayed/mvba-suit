using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyCaseParticipantReact : RequestHandler<PopulateBankruptcyCaseParticipantReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyCaseParticipantReact(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateParticipantFieldsReact source, Participant participant)
        {
            if (!source.IsValid<Participant>(out var alert))
            {
                return alert;
            }

            var bankruptcyParticipantType = BankruptcyParticipantType.GetFor(source.ParticipantType);
            participant.ParticipantType = bankruptcyParticipantType.OrDefault();
            if (bankruptcyParticipantType is null || bankruptcyParticipantType == BankruptcyParticipantType.Custom)
            {
                participant.CustomParticipantType = source.ParticipantType;
            }
            else
            {
                participant.CustomParticipantType = null;
            }
            participant.Name = source.Name;
            participant.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;

            SyncProSeAttorney(source, participant);
            if (source.IsProSe)
            {
                // remove non-ProSe attorneys
                foreach (var attorney in participant.Attorneys.ToList())
                {
                    if (attorney.IsProSe)
                    {
                        continue;
                    }

                    participant.Attorneys.Remove(attorney);
                    attorney.RepresentedParties.Remove(participant);
                }
            }
            else
            {
                if (!(source.LinkedAttorneys is null))
                {
                    foreach (var attorneyId in source.LinkedAttorneys)
                    {
                        var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(attorneyId); // checked
                        participant.Attorneys.Add(bankruptcyAttorney);
                        bankruptcyAttorney.RepresentedParties.Add(participant);
                    }
                }

                foreach (var attorney in participant.Attorneys.ToList())
                {
                    if (source.LinkedAttorneys is null || !source.LinkedAttorneys.Contains(attorney.Id.ToString()))
                    {
                        participant.Attorneys.Remove(attorney);
                        attorney.RepresentedParties.Remove(participant);
                    }
                }
            }

            if (participant.ParticipantType == BankruptcyParticipantType.Debtor)
            {
                participant.SSN = source.Ssn;
                participant.CorporateTaxId = source.CorporateTaxId;
                if (source.IsProSe)
                {
                    participant.Email = source.Email;
                    participant.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
                    participant.ServiceType = BankruptcyServiceType.GetFor(source.ServiceTypeKey).OrDefault();
                }
                else
                {
                    participant.Email = null;  // should not be exposed on the UI, but may not be cleared if user changes ProSe or participant type
                    participant.Phone = null;
                    participant.ServiceType = null;
                }

                if (!string.IsNullOrEmpty(source.Fax?.Number))
                {
                    return Alert.Failure("Debtors do not have Fax numbers.");
                }
                participant.Fax = null;
                MapAkas(source.AKAs, participant);
                MapFkas(source.FKAs, participant);
            }
            else
            {
                participant.SSN = null; // should not be exposed on the UI, but may not be cleared if user changes participant type
                participant.CorporateTaxId = null; // should not be exposed on the UI, but may not be cleared if user changes participant type
                participant.Email = source.Email;
                participant.ServiceType = BankruptcyServiceType.GetFor(source.ServiceTypeKey).OrDefault(); // checked
                participant.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
                participant.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
                MapAkas(new List<string>(), participant); // forces removal of AKAs
                MapFkas(new List<string>(), participant); // forces removal of FKAs
            }

            return Alert.Empty();
        }

        private static void MapStringsToOtherNames([CanBeNull] IList<string> source, ICollection<AlternateName> masterList, AlternateNameType type)
        {
            var newItems = source is null ? new List<string>() : source.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct().ToList();
            var currentItems = masterList.Where(x => x.NameType == type).ToList();
            var currentItemsLookup = currentItems.Select(x => x.Name).ToHashSet();
            foreach (var item in newItems)
            {
                if (currentItemsLookup.Contains(item))
                {
                    continue;
                }

                masterList.Add(new AlternateName
                {
                    NameType = type,
                    Name = item
                });
            }

            foreach (var item in currentItems.Where(currentAka => !newItems.Contains(currentAka.Name)))
            {
                masterList.Remove(item);
            }
        }

        private static void MapAkas(IList<string> sourceAKAs, Participant participant)
        {
            var newItems = sourceAKAs;
            var masterList = participant.OtherNames;
            MapStringsToOtherNames(newItems, masterList, AlternateNameType.AKA);
        }

        private static void MapFkas(IList<string> sourceFKAs, Participant participant)
        {
            var newItems = sourceFKAs;
            var masterList = participant.OtherNames;
            MapStringsToOtherNames(newItems, masterList, AlternateNameType.FKA);
        }

        private void SyncProSeAttorney(IHavePopulateParticipantFieldsReact source, Participant participant)
        {
            var currentAttorneysLookup = participant.Attorneys.ToHashSet();
            if (!source.IsProSe)
            {
                var proSeAttorneysForThisParticipant = currentAttorneysLookup.Where(x => x.IsProSe).ToList();
                if (proSeAttorneysForThisParticipant.Any())
                {
                    foreach (var attorney in proSeAttorneysForThisParticipant)
                    {
                        _repository.Delete(attorney);
                        participant.BankruptcyCase.Attorneys.Remove(attorney);
                        participant.Attorneys.Remove(attorney);
                    }
                }
            }
            else
            {
                var attorney = currentAttorneysLookup.FirstOrDefault(x => x.IsProSe) ?? new BankruptcyAttorney();

                attorney.Name = source.Name;
                attorney.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
                attorney.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
                attorney.Email = source.Email;
                attorney.IsProSe = true;

                if (attorney.Id == 0)
                {
                    participant.Attorneys.Add(attorney);
                    participant.BankruptcyCase.Attorneys.Add(attorney);
                }
            }
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Participant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Participant participant, IHavePopulateParticipantFieldsReact source)
            {
                Participant = participant;
                Source = source;
            }

            public Participant Participant { get; }
            public IHavePopulateParticipantFieldsReact Source { get; }
        }
    }
}