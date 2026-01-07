using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateDataloadSubjurisdictionConversionCodes : RequestHandler<UpdateDataloadSubjurisdictionConversionCodes.Request>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateDataloadSubjurisdictionConversionCodes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private void Update([NotNull] IList<CodeWithMappingOptionsModel> source, JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, Jurisdiction jurisdiction)
        {
            if (!source.Any())
            {
                return;
            }

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            foreach (var item in source)
            {
                if (jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Any(x => x.TheirCode == item.Code))
                {
                    continue;
                }

                if (string.IsNullOrEmpty(item.Options.SelectedValue?.Key))
                {
                    continue;
                }

                var subjurisdiction = subjurisdictionCache.TryGet(item.Options.SelectedValue.Key);
                if (subjurisdiction is null)
                {
                    continue;
                }

                jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Add(new DataloadMappingCode
                {
                    TheirCode = item.Code,
                    OurCode = subjurisdiction.SubjurisdictionCode,
                    JurisdictionKey = jurisdiction.Key,
                    MatchType = StringMatchType.Is,
                    Ignore = item.Ignore
                });
            }
        }

        protected override void Handle(Request request)
        {
            Update(request.Source, request.Destination, request.Jurisdiction);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(
                [NotNull] IList<CodeWithMappingOptionsModel> source,
                JurisdictionDataloadMappingCodes destination,
                Jurisdiction jurisdiction)
            {
                Source = source;
                Destination = destination;
                Jurisdiction = jurisdiction;
            }

            public IList<CodeWithMappingOptionsModel> Source { get; }
            public JurisdictionDataloadMappingCodes Destination { get; }
            public Jurisdiction Jurisdiction { get; }
        }
    }
}