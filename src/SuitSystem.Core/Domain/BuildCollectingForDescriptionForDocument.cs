using System;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Domain
{
    public class CollectingForModel
    {
        public string Name { get; set; }
        public string ClientSubjurisdiction { get; set; }
        public string CollectingFor { get; set; }
    }

    [UsedImplicitly]
    public sealed class GetCollectingForDescriptionIsMatch : RequestHandler<GetCollectingForDescriptionIsMatch.Request, bool>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCollectingForDescriptionIsMatch(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(Party party, IHaveSubjurisdiction taxRecord)
        {
            if (!taxRecord.Subjurisdiction.IsClient)
            {
                return false;
            }

            if (taxRecord.Subjurisdiction.SelfCollect)
            {
                return taxRecord.Subjurisdiction == party.ClientSubjurisdiction;
            }

            if (!(party.ClientSubjurisdiction is null) && taxRecord.Subjurisdiction.SuitName == party.ClientSubjurisdiction.SuitName)
            {
                return true;
            }

            var collectingFor = _mediator.Send(new GetCollectingForList.Request(party)).Result;
            if (collectingFor.NonSelfCollecting.Any(x => x.Name == taxRecord.Subjurisdiction.SuitName))
            {
                return true;
            }

            return false;
        }

        protected override bool Handle(Request request)
        {
            return IsMatch(request.Party, request.TaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request([NotNull] Party party, [NotNull] IHaveSubjurisdiction taxRecord)
            {
                Party = party;
                TaxRecord = taxRecord;
            }

            [NotNull]
            public Party Party { get; }
            [NotNull]
            public IHaveSubjurisdiction TaxRecord { get; }
        }
    }

    [UsedImplicitly]
    public sealed class BuildCollectingForDescriptionForDocument : RequestHandler<BuildCollectingForDescriptionForDocument.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildCollectingForDescriptionForDocument(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public string BuildForDocument(Party party)
        {
            var collectingForListBySelfCollectingStatus = _mediator.Send(new GetCollectingForList.Request(party)).Result;
            return BuildForDocument(collectingForListBySelfCollectingStatus);
        }

        private string BuildForDocument(Claimant claimant)
        {
            var collectingForList = _mediator.Send(new BuildCollectingForList.Request(claimant)).Result;
            return BuildForDocument(new CollectingForListBySelfCollectingStatus(collectingForList));
        }

        private static string BuildForDocument(CollectingForListBySelfCollectingStatus collectingForListBySelfCollectingStatus)
        {
            var result = new StringBuilder();
            result.Append(collectingForListBySelfCollectingStatus.Name);

            if (!collectingForListBySelfCollectingStatus.HasSubjurisdictions)
            {
                return result.ToString();
            }

            var nonSelfCollecting = collectingForListBySelfCollectingStatus.NonSelfCollecting
                .OrderByDescending(x => x.DisplayOrderNumber)
                .Select(x => x.Name)
                .ToList();

            if (!nonSelfCollecting.Any())
            {
                return result.ToString();
            }

            result.Append(", collecting property taxes for ");

            var selfCollecting = collectingForListBySelfCollectingStatus.SelfCollecting;

            if (selfCollecting.Any())
            {
                result.Append("itself and for ");
            }

            var last = nonSelfCollecting.First();
            var others = nonSelfCollecting.Skip(1).ToList();
            if (others.Any())
            {
                others.Reverse();
                var commaDelimited = string.Join(", ", others.ToArray());

                result.Append(commaDelimited);
                result.Append(" and ");
            }

            result.Append(last);

            return result.ToString();
        }

        protected override string Handle(Request request)
        {
            if (!(request.Claimant is null))
            {
                return BuildForDocument(request.Claimant);
            }

            if (!(request.Party is null))
            {
                return BuildForDocument(request.Party);
            }

            throw new ArgumentException("Don't know how to " + nameof(BuildCollectingForDescriptionForDocument) + " with null party or claimant.");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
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
}