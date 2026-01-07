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
    public sealed class PopulateBankruptcyCaseParticipantAngular : RequestHandler<PopulateBankruptcyCaseParticipantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyCaseParticipantAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateParticipantFieldsAngular source, Participant participant)
        {
            if (!source.IsValid<Participant>(out var alert))
            {
                return alert;
            }

            participant.ParticipantType = source.ParticipantType.SelectedValue?.Key == BankruptcyParticipantType.Custom.Key ? BankruptcyParticipantType.Custom : BankruptcyParticipantType.GetFor(source.ParticipantType.SelectedValue?.Key).OrDefault();
            participant.CustomParticipantType = source.ParticipantType.SelectedValue?.Key == BankruptcyParticipantType.Custom.Key ? source.CustomParticipantType?.Trim() ?? "" : "";
            participant.Name = source.Name;
            participant.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            participant.Attorneys.Where(x => !x.IsProSe).ToList().Clear();

            MapProSe(source, participant);
            if (!source.IsProSe)
            {
                var currentAttorneys = participant.Attorneys.ToDictionary(x => x.Id);
                var selectedAttorneys = source.Attorneys.Where(x => x.Selected).Select(x => x.Id).ToHashSet();
                var attorneysToRemove = currentAttorneys.Values.Where(x => !selectedAttorneys.Contains(x.Id)).ToList();
                foreach (var bankruptcyAttorney in attorneysToRemove)
                {
                    participant.Attorneys.Remove(bankruptcyAttorney);
                    bankruptcyAttorney.RepresentedParties.Remove(participant);
                }
                var attorneysToAdd = selectedAttorneys.Where(x => !currentAttorneys.ContainsKey(x)).ToList();
                foreach (var bankruptcyAttorneyId in attorneysToAdd)
                {
                    var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(bankruptcyAttorneyId); // checked
                    participant.Attorneys.Add(bankruptcyAttorney);
                    bankruptcyAttorney.RepresentedParties.Add(participant);
                }
            }

            if (source.Rules.IsDebtor)
            {
                participant.SSN = source.SSN;
                participant.CorporateTaxId = source.CorporateTaxId;
                participant.Email = null;
                participant.ServiceType = null;
                participant.Phone = null;
                participant.Fax = null;
                MapAkas(source, participant);
                MapFkas(source, participant);
            }
            else
            {
                participant.SSN = null;
                participant.CorporateTaxId = null;
                participant.Email = source.Email;
                participant.ServiceType = BankruptcyServiceType.GetFor(source.ServiceType?.SelectedValue?.Key); // checked
                participant.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
                participant.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            }

            return Alert.Empty();
        }

        private static void MapStringsToOtherNames([CanBeNull] string source, ICollection<AlternateName> masterList, AlternateNameType type)
        {
            var newItems = source is null ? new List<string>() : source.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0).Distinct().ToList();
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

        private static void MapAkas(IHavePopulateParticipantFieldsAngular source, Participant participant)
        {
            var newItems = source.AKAs;
            var masterList = participant.OtherNames;
            MapStringsToOtherNames(newItems, masterList, AlternateNameType.AKA);
        }

        private static void MapFkas(IHavePopulateParticipantFieldsAngular source, Participant participant)
        {
            var newItems = source.FKAs;
            var masterList = participant.OtherNames;
            MapStringsToOtherNames(newItems, masterList, AlternateNameType.FKA);
        }

        private void MapProSe(IHavePopulateParticipantFieldsAngular source, Participant participant)
        {
            var currentAttorneysLookup = participant.Attorneys.ToHashSet();
            if (!source.IsProSe)
            {
                var prose = currentAttorneysLookup.FirstOrDefault(x => x.IsProSe);
                if (!(prose is null))
                {
                    _repository.Delete(prose);
                    participant.BankruptcyCase.Attorneys.Remove(prose);
                    participant.Attorneys.Remove(prose);
                }
            }
            else
            {
                var prose = currentAttorneysLookup.FirstOrDefault(x => x.IsProSe) ?? new BankruptcyAttorney();

                prose.Name = source.Name;
                prose.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
                prose.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
                prose.Email = source.Email;
                prose.IsProSe = true;

                if (prose.Id == 0)
                {
                    participant.Attorneys.Add(prose);
                    participant.BankruptcyCase.Attorneys.Add(prose);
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
            public Request(Participant participant, IHavePopulateParticipantFieldsAngular source)
            {
                Participant = participant;
                Source = source;
            }

            public Participant Participant { get; }
            public IHavePopulateParticipantFieldsAngular Source { get; }
        }
    }
}