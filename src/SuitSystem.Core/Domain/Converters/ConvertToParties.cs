using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain.Converters
{
    [UsedImplicitly]
    public sealed class ConvertToParties : RequestHandler<ConvertToParties.Request, IEnumerable<Party>>
    {
        public static IEnumerable<Party> Convert(IReadOnlyList<TractPropertyAccount> tractPropertyAccounts)
        {
            var subjurisdictions = tractPropertyAccounts
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.Subjurisdiction)
                .GroupBy(x => x.Jurisdiction.Id + "|" + x.SuitName)
                .Select(x => x.First());

            var namingInfos = subjurisdictions
                .Select(x => new
                {
                    Subjurisdiction = x,
                    NamingInfo = new PlaintiffNamingInfo(x)
                })
                .OrderBy(x => x.NamingInfo.ProcessingSequence);

            var @case = tractPropertyAccounts.Select(x => x.Tract.Case).FirstOrDefault().ToNonNull();
            var parties = namingInfos
                .Select(x => CreateOrGetParty(@case, x.Subjurisdiction, x.NamingInfo.GetPlaintiffName(), tractPropertyAccounts.First().Tract.Case.SuitType, x.NamingInfo.ProcessingSequence))
                .Distinct();

            return parties;
        }

        [NotNull]
        private static Party CreateOrGetParty([NotNull] Case @case, [NotNull] Subjurisdiction subjurisdiction, [NotNull] string plaintiffName, [NotNull] SuitType suitType, int displayOrderNumber)
        {
            var matchingParty = @case.Parties.FirstOrDefault(x => x.Name == plaintiffName);
            if (!(matchingParty is null))
            {
                return matchingParty;
            }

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
                DisplayOrderNumber = displayOrderNumber,
                Case = @case
            };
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
                DisplayOrderNumber = displayOrderNumber,
                Case = new Case()
            };
        }

        protected override IEnumerable<Party> Handle(Request request)
        {
            return Convert(request.TractPropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Party>>
        {
            public Request([NotNull] IReadOnlyList<TractPropertyAccount> tractPropertyAccounts)
            {
                TractPropertyAccounts = tractPropertyAccounts;
            }

            [NotNull]
            public IReadOnlyList<TractPropertyAccount> TractPropertyAccounts { get; }
        }
    }
}