using System.Collections.Generic;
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
    public sealed class UpdateDataloadHoldConversionCodes : RequestHandler<UpdateDataloadHoldConversionCodes.Request>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static readonly string DdlKey = "Hold";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateDataloadHoldConversionCodes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private void Update(IEnumerable<CodeWithMappingOptionsModel> source, JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, Jurisdiction jurisdiction)
        {
            var items = source
                .Where(x => !(x.Options.SelectedValue is null) && x.Options.SelectedValue.Key == DdlKey)
                .ToList();
            if (!items.Any())
            {
                return;
            }

            foreach (var item in items)
            {
                var ignore = item.Ignore;

                if (string.IsNullOrEmpty(item.HoldOptions?.SelectedValue?.Key))
                {
                    if (ignore)
                    {
                        jurisdictionDataloadMappingCodes.HoldMappingCodes.Add(new DataloadMappingCode
                        {
                            TheirCode = item.Code,
                            OurCode = null,
                            JurisdictionKey = jurisdiction.Key,
                            Ignore = true,
                            MatchType = StringMatchType.Is
                        });
                    }

                    continue;
                }

                if (item.Code == Constants.Dataload.EmptyCodeMarker)
                {
                    item.Code = "";
                }

                if (jurisdictionDataloadMappingCodes.HoldMappingCodes.Any(x => x.TheirCode == item.Code))
                {
                    continue;
                }

                var hold = _mediator.GetUserSelectableHoldsInDisplayOrder().FirstOrDefault(x => x.Key == item.HoldOptions.SelectedValue.Key);
                if (hold is null)
                {
                    continue;
                }

                jurisdictionDataloadMappingCodes.HoldMappingCodes.Add(new DataloadMappingCode
                {
                    TheirCode = item.Code,
                    OurCode = hold.HoldCode,
                    JurisdictionKey = jurisdiction.Key,
                    Ignore = ignore,
                    MatchType = StringMatchType.Is
                });
            }
        }

        protected override void Handle(Request request)
        {
            Update(request.Source, request.Destination, request.Jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(
                IList<CodeWithMappingOptionsModel> source,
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