using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Domain
{
    [UsedImplicitly]
    public sealed class BuildCollectingForList : RequestHandler<BuildCollectingForList.Request, CollectingForList>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildCollectingForList(
            IRepository repository)
        {
            _repository = repository;
        }

        public CollectingForList BuildFor(Party party)
        {
            if (!(party.ClientSubjurisdiction is null))
            {
                if (party.ClientSubjurisdiction.Jurisdiction.SubjurisdictionsArePlaintiffs)
                {
                    return new CollectingForList(party.Name);
                }
            }

            var subjurisdictionsInOtherParties = party.Case.Parties
                .Except(new[] { party })
                .Where(x => !(x.ClientSubjurisdiction is null))
                .Select(x => x.ClientSubjurisdiction)
                .ToList();
            var subjurisdictions = _repository
                .GetAll(new GenericDomainQuery<TractTaxRecord>(x => x.TractPropertyAccount.Tract.Case.Id == party.Case.Id && !x.TractPropertyAccount.Tract.Inactive))
                .Select(x => x.Subjurisdiction)
                .Where(x => party.ClientSubjurisdiction is null || x.Jurisdiction == party.ClientSubjurisdiction.Jurisdiction)
                .Except(subjurisdictionsInOtherParties)
                .GroupBy(x => x.Jurisdiction.Id)
                .ToList();

            var namingInfos = subjurisdictions
                .Select(x => new
                {
                    NamingInfo = new PlaintiffNamingInfo(x.First()),
                    Subjurisdictions = x.ToList()
                })
                .ToList();

            if (!subjurisdictions.Any())
            {
                return new CollectingForList(party.Name);
            }

            if (subjurisdictions.First().First().Jurisdiction.SubjurisdictionsArePlaintiffs)
            {
                if (party.ClientType == ClientType.NonMvbaClient)
                {
                    var thisSubjParty = namingInfos.SingleOrDefault(x => x.NamingInfo.GetPlaintiffName() == party.Name);
                    if (thisSubjParty is null)
                    {
                        return new CollectingForList(party.Name);
                    }
                }

                return new CollectingForList(subjurisdictions.First().First().SuitName);
            }

            var thisParty = namingInfos.SingleOrDefault(x => x.NamingInfo.GetPlaintiffName() == party.Name);
            if (thisParty is null)
            {
                return new CollectingForList(party.Name);
            }

            var result = new CollectingForList(thisParty.NamingInfo.JurisdictionPlaintiffName);
            var thisPlaintiffSubjurisdictions = thisParty.Subjurisdictions;

            // get the subjurisdiction ids for the "them"
            var partyType = SuitCaseEntityType.Plaintiff;
            if (party.Case.SuitType == SuitType.Suit || party.Case.SuitType == SuitType.TaxWarrant)
            {
                partyType = SuitCaseEntityType.Intervenor;
            }

            var nonClientSubjurisdictionIds = party.Case.Parties
                .Where(x => x.PartyType == partyType)
                .Where(x => x.ClientType == ClientType.MvbaClient)
                .Select(x => x.ClientSubjurisdiction?.Id??0)
                .ToHashSet();

            return BuildCollectingFor(result, thisPlaintiffSubjurisdictions, nonClientSubjurisdictionIds);
        }

        public static CollectingForList BuildFor(Claimant claimant)
        {
            var claimantName = claimant.Jurisdiction.PlaintiffLongName;
            if (claimant.Jurisdiction.SubjurisdictionsArePlaintiffs)
            {
                return new CollectingForList(claimantName);
            }

            var subjurisdictions = claimant.BankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .SelectMany(x => x.BankruptcyTaxRecords)
                .Select(x => x.Subjurisdiction)
                .GroupBy(x => x.Jurisdiction.Id)
                .Where(x => x.Key == claimant.Jurisdiction.Id)
                .ToList();

            var namingInfos = subjurisdictions
                .Select(x => new
                {
                    NamingInfo = new PlaintiffNamingInfo(x.First()),
                    Subjurisdictions = x.ToList()
                })
                .ToList();

            if (!subjurisdictions.Any())
            {
                return new CollectingForList(claimantName);
            }

            if (subjurisdictions.First().First().Jurisdiction.SubjurisdictionsArePlaintiffs)
            {
                return new CollectingForList(subjurisdictions.First().First().SuitName);
            }

            var thisParty = namingInfos.SingleOrDefault(x => x.NamingInfo.GetPlaintiffName() == claimantName);
            if (thisParty is null)
            {
                return new CollectingForList(claimantName);
            }

            var result = new CollectingForList(thisParty.NamingInfo.JurisdictionPlaintiffName);
            var thisPlaintiffSubjurisdictions = thisParty.Subjurisdictions;

            // get the subjurisdiction ids for the "them"
            var nonClientSubjurisdictionIds = new HashSet<int>();
            return BuildCollectingFor(result, thisPlaintiffSubjurisdictions, nonClientSubjurisdictionIds);
        }

        private static CollectingForList BuildCollectingFor(CollectingForList result, IList<Subjurisdiction> thisPlaintiffSubjurisdictions, ICollection<int> nonClientSubjurisdictionIds)
        {
            var nonSelfCollecting = GetNonSelfCollecting(thisPlaintiffSubjurisdictions, nonClientSubjurisdictionIds);

            var selfCollecting = GetSelfCollecting(thisPlaintiffSubjurisdictions, nonClientSubjurisdictionIds);

            if (selfCollecting.Any())
            {
                foreach (var item in selfCollecting)
                {
                    result.Subjurisdictions.Add(new CollectingForSubjurisdiction
                    {
                        IsSelfCollecting = true,
                        Name = item.SuitName,
                        DisplayOrderNumber = item.DisplayOrderNumber
                    });
                }
            }

            if (nonSelfCollecting.Any())
            {
                foreach (var item in nonSelfCollecting)
                {
                    result.Subjurisdictions.Add(new CollectingForSubjurisdiction
                    {
                        IsSelfCollecting = false,
                        Name = item.SuitName,
                        DisplayOrderNumber = item.DisplayOrderNumber
                    });
                }
            }

            return result;
        }

        private static IList<Subjurisdiction> GetNonSelfCollecting(
            IList<Subjurisdiction> thisPartySubjurisdictions,
            ICollection<int> nonClientSubjurisdictionIds)
        {
            var selfCollecting = GetSelfCollecting(thisPartySubjurisdictions, nonClientSubjurisdictionIds)
                .Select(x => x.SuitName)
                .ToHashSet();

            var nonSelfCollecting = thisPartySubjurisdictions
                .Where(x => !selfCollecting.Contains(x.SuitName))
                .Where(x => !nonClientSubjurisdictionIds.Contains(x.Id))
                .GroupBy(x => x.SuitName)
                .Select(x => x.First())
                .OrderBy(x => x.DisplayOrderNumber)
                .ToList();
            return nonSelfCollecting;
        }

        private static IList<Subjurisdiction> GetSelfCollecting(
            IEnumerable<Subjurisdiction> thisPartySubjurisdictions,
            ICollection<int> nonClientSubjurisdictionIds)
        {
            return thisPartySubjurisdictions
                .Where(x => !nonClientSubjurisdictionIds.Contains(x.Id))
                .Where(x => x.SelfCollect || x.SuitName == x.Jurisdiction.PlaintiffLongName)
                .ToList();
        }

        protected override CollectingForList Handle(Request request)
        {
            if (!(request.Party is null))
            {
                return BuildFor(request.Party);
            }

            return BuildFor(request.Claimant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CollectingForList>
        {
            public Request([NotNull] Party party)
            {
                Party = party;
            }

            public Request([NotNull] Claimant claimant)
            {
                Claimant = claimant;
            }

            [CanBeNull]
            public Claimant Claimant { get; }
            [CanBeNull]
            public Party Party { get; }
        }
    }

    public class CollectingForListBySelfCollectingStatus
    {
        [System.Diagnostics.DebuggerStepThrough]
        public CollectingForListBySelfCollectingStatus(CollectingForList collectingForList)
        {
            Name = collectingForList.Name;
            SelfCollecting = collectingForList.Subjurisdictions.Where(x => x.IsSelfCollecting).OrderBy(x => x.DisplayOrderNumber).ToList();
            NonSelfCollecting = collectingForList.Subjurisdictions.Where(x => !x.IsSelfCollecting).OrderBy(x => x.DisplayOrderNumber).ToList();
            HasSubjurisdictions = SelfCollecting.Any() || NonSelfCollecting.Any();
        }

        public bool HasSubjurisdictions { get; }
        public string Name { get; }
        public IList<CollectingForSubjurisdiction> NonSelfCollecting { get; }
        public IList<CollectingForSubjurisdiction> SelfCollecting { get; }
    }

    public class CollectingForList
    {
        [System.Diagnostics.DebuggerStepThrough]
        public CollectingForList(string plaintiffSuitName)
        {
            Name = plaintiffSuitName;
            Subjurisdictions = new List<CollectingForSubjurisdiction>();
        }

        public string Name { get; }
        public IList<CollectingForSubjurisdiction> Subjurisdictions { get; }
    }

    public class CollectingForSubjurisdiction
    {
        public int DisplayOrderNumber { get; set; }
        public bool IsSelfCollecting { get; set; }
        public string Name { get; set; }
    }
}