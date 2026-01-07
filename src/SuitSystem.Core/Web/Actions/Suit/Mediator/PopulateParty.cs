using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateParty : RequestHandler<PopulateParty.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateParty(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulatePartyFields source, Party party)
        {
            var mvbaClientName = source.MvbaClient.SelectedValue?.Key;
            if (mvbaClientName != ClientType.NonMvbaClient.Key)
            {
                var clientSubjurisdictionId = mvbaClientName; // <---------- field has 2 different types
                var (subjurisdiction, subjurisdictionAlert) = _mediator.TryGetSubjurisdictionOrAlert(clientSubjurisdictionId);
                if (subjurisdiction is null)
                {
                    return subjurisdictionAlert;
                }
                source.Name = subjurisdiction.SuitName; // <---------------------- sets name on source before IsValid is called b/c required on domain object but no displayed on ui in this situation
                party.Name = subjurisdiction.SuitName;
                party.ClientSubjurisdiction = subjurisdiction;
                party.ClientType = ClientType.MvbaClient;
                party.InterventionDate = null;
                party.InterventionWasFiled = false;
            }

            if (!source.IsValid<Party>(out var alert))
            {
                return alert;
            }

            party.PartyType = SuitCaseEntityType.GetFor(source.PartyType.SelectedKey);
            if (mvbaClientName == ClientType.NonMvbaClient.Key)
            {
                party.Name = source.Name ?? "";
                party.ClientType = ClientType.NonMvbaClient;
                if (!(source.Attorney is null))
                {
                    PopulateNonMvbaAttorney.LogAttorneyChanges(party.ExternalAttorney, source.Attorney, typeof(Party), party.Id);
                    var attorney = party.ExternalAttorney ?? new NonMvbaAttorney();

                    var populateAlert = _mediator.Send(new PopulateNonMvbaAttorney.Request(attorney, source.Attorney)).Result;
                    if (!populateAlert.IsSuccess())
                    {
                        return populateAlert;
                    }

                    party.ExternalAttorney = attorney;
                }
            }

            if (party.PartyType == SuitCaseEntityType.Intervenor)
            {
                var interventionDate = source.InterventionDate.TryGetDate();
                party.InterventionDate = interventionDate;
                party.InterventionWasFiled = source.InterventionWasFiled;
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulatePartyFields source, Party party)
            {
                Source = source;
                Party = party;
            }

            public IHavePopulatePartyFields Source { get; }
            public Party Party { get; }
        }
    }
}