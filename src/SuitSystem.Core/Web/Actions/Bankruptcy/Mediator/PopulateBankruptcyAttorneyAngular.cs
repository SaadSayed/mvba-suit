using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyAttorneyAngular : RequestHandler<PopulateBankruptcyAttorneyAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyAttorneyAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateBankruptcyAttorneyFieldsAngular source, BankruptcyAttorney attorney)
        {
            if (!source.IsValid<BankruptcyAttorney>(out var alert))
            {
                return alert;
            }

            attorney.Name = source.Name;
            attorney.FirmName = source.FirmName;
            attorney.Email = source.Email;
            attorney.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            attorney.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            attorney.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            attorney.ServiceType = BankruptcyServiceType.GetFor(source.ServiceTypeKey) ?? BankruptcyServiceType.ElectronicNotification;
            attorney.Inactive = BankruptcyParticipantStatus.GetFor(source.StatusKey).OrDefault() == BankruptcyParticipantStatus.Inactive;
            MapParticipants(attorney, source.Participants);

            return Alert.Empty();
        }

        private void MapParticipants(BankruptcyAttorney attorney, IList<SelectedValueWithIdAndSelected> source)
        {
            if (source is null)
            {
                return;
            }
            var newParticipants = _repository.GetAll(new GetMultipleDomainEntitiesById<Participant>(source.Where(x => x.Selected).Select(x => x.Id).ToList()));
            var newParticipantLookup = newParticipants.ToHashSet();
            var currentParticipantLookup = attorney.RepresentedParties.ToHashSet();

            // update the link from the participant side
            // also add it to the attorney but this only affects what the user sees when the page rebuilds
            currentParticipantLookup.Where(x => !newParticipantLookup.Contains(x)).ForEach(x =>
            {
                x.Attorneys.Remove(attorney);
                attorney.RepresentedParties.Remove(x);
            });
            newParticipants.Where(x => !currentParticipantLookup.Contains(x)).ForEach(x =>
            {
                x.Attorneys.Add(attorney);
                attorney.RepresentedParties.Add(x);
            });
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateBankruptcyAttorneyFieldsAngular source, BankruptcyAttorney attorney)
            {
                Source = source;
                Attorney = attorney;
            }

            public IHavePopulateBankruptcyAttorneyFieldsAngular Source { get; }
            public BankruptcyAttorney Attorney { get; }
        }
    }
}