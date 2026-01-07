using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToPartiesAction : RequestHandler<ConvertToPartiesAction.Request, IEnumerable<Party>>
    {
        private static IEnumerable<Party> Convert(Tract tract)
        {
            return Convert(TractPropertyAccountFilter.Active.GetFrom(tract), tract.Case.SuitType, tract.Case.Parties.ToArray());
        }

        private static IEnumerable<Party> Convert(TractPropertyAccount tractPropertyAccount)
        {
            return Convert(new[] { tractPropertyAccount }, tractPropertyAccount.Tract.Case.SuitType, tractPropertyAccount.Tract.Case.Parties.ToArray());
        }

        public static IEnumerable<Party> Convert(IList<Tract> tracts)
        {
            return Convert(tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)), tracts.First().Case.SuitType, tracts.First().Case.Parties.ToArray());
        }

        private static IEnumerable<Party> Convert(IEnumerable<TractPropertyAccount> tractPropertyAccounts, SuitType suitType, IList<Party> existingParties)
        {
            var existingPartySubjurisdictions = existingParties.Select(x => x.ClientSubjurisdiction).Where(x => !(x is null)).ToHashSet();

            var subjurisdictions = tractPropertyAccounts
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.Subjurisdiction)
                .Where(x => !existingPartySubjurisdictions.Contains(x))
                .GroupBy(x => new
                {
                    x.Jurisdiction.Id,
                    x.SuitName
                })
                .Select(x => x.First())
                .ToArray();

            var existingNonManualPartyNames = existingParties.Where(x => !(x.ClientSubjurisdiction is null)).Select(x => x.Name).ToList();

            var namingInfos = subjurisdictions
                .Select(x => new
                {
                    Subjurisdiction = x,
                    NamingInfo = new PlaintiffNamingInfo(x)
                })
                .Where(x => !existingNonManualPartyNames.Contains(x.NamingInfo.GetPlaintiffName()))
                .OrderBy(x => x.NamingInfo.ProcessingSequence)
                .ToList();

            var parties = namingInfos
                .Select(x => CreateParty(x.Subjurisdiction, x.NamingInfo.GetPlaintiffName(), suitType, x.NamingInfo.ProcessingSequence))
                .Distinct();

            return parties;
        }

        [NotNull]
        public static Party CreateParty([NotNull] Subjurisdiction subjurisdiction, [NotNull] string plaintiffName, [NotNull] SuitType suitType, int displayOrderNumber)
        {
            SuitCaseEntityType partyType;
            if (subjurisdiction.IsClient)
            {
                partyType = suitType == SuitType.Suit || suitType == SuitType.TaxWarrant ? SuitCaseEntityType.Plaintiff : SuitCaseEntityType.Intervenor;
            }
            else
            {
                partyType = suitType == SuitType.Intervention ? SuitCaseEntityType.Plaintiff : SuitCaseEntityType.Intervenor;
            }

            return new Party
            {
                Name = plaintiffName,
                ClientType = ClientType.MvbaClient,
                PartyType = partyType,
                ClientSubjurisdiction = subjurisdiction,
                DisplayOrderNumber = displayOrderNumber
            };
        }

        protected override IEnumerable<Party> Handle(Request request)
        {
            if (!(request.TractPropertyAccount is null))
            {
                return Convert(request.TractPropertyAccount);
            }

            if (!(request.Tract is null))
            {
                return Convert(request.Tract);
            }

            return Convert(request.Tracts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Party>>
        {
            public Request([NotNull] TractPropertyAccount tractPropertyAccount)
            {
                TractPropertyAccount = tractPropertyAccount;
            }

            public Request([NotNull] Tract tract)
            {
                Tract = tract;
            }

            public Request([NotNull] IList<Tract> tracts)
            {
                Tracts = tracts;
            }

            public IList<Tract> Tracts { get; }
            public Tract Tract { get; }
            public TractPropertyAccount TractPropertyAccount { get; }
        }
    }
}