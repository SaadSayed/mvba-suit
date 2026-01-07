using System;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class BuildCollectingForDescriptionForWeb : RequestHandler<BuildCollectingForDescriptionForWeb.Request, CollectingForModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildCollectingForDescriptionForWeb(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public CollectingForModel BuildForWeb(Party party)
        {
            var collectingForListBySelfCollectingStatus = _mediator.Send(new GetCollectingForList.Request(party)).Result;

            var model = new CollectingForModel
            {
                Name = collectingForListBySelfCollectingStatus.Name
            };

            var result = new StringBuilder();
            var collectingFor = new StringBuilder();
            collectingFor.Append(collectingForListBySelfCollectingStatus.Name);

            if (!collectingForListBySelfCollectingStatus.HasSubjurisdictions)
            {
                if (!(party.ClientSubjurisdiction is null))
                {
                    // e.g. Hill: City of Whitney vs Hill appraisal dist City of Whitney
                    var anyOtherSubjurisdictionsWithSameName = party.ClientSubjurisdiction
                        .Jurisdiction
                        .County
                        .CollectableJurisdictions
                        .Where(x => !x.Inactive)
                        .SelectMany(x => x.Subjurisdictions)
                        .Where(x => x.IsClient)
                        .Count(x => x.ContractLongName == party.ClientSubjurisdiction.ContractLongName) != 1;

                    if (anyOtherSubjurisdictionsWithSameName)
                    {
                        result.Append(" (");
                        result.Append(party.ClientSubjurisdiction.Jurisdiction.ContractSortName);
                        result.Append(")");
                    }

                    model.ClientSubjurisdiction = result.ToString();
                    collectingFor.Append(result);
                }

                model.CollectingFor = collectingFor.ToString();
                return model;
            }

            var nonSelfCollecting = collectingForListBySelfCollectingStatus.NonSelfCollecting
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => x.Name)
                .ToList();

            if (!nonSelfCollecting.Any())
            {
                return model;
            }

            collectingFor.Append(Environment.NewLine + "\t");
            result.Append("\t");

            if (nonSelfCollecting.Any())
            {
                var commaDelimited = string.Join(Environment.NewLine + "\t", nonSelfCollecting.ToArray());

                result.Append(commaDelimited);
                collectingFor.Append(commaDelimited);
            }

            model.ClientSubjurisdiction = result.ToString();
            model.CollectingFor = collectingFor.ToString();
            return model;
        }

        protected override CollectingForModel Handle(Request request)
        {
            return BuildForWeb(request.Party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CollectingForModel>
        {
            public Request([NotNull] Party party)
            {
                Party = party;
            }

            [NotNull]
            public Party Party { get; }
        }
    }
}