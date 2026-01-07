using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateDataloadPropertyTypeConversionCodes : RequestHandler<UpdateDataloadPropertyTypeConversionCodes.Request>
    {
        public static readonly string DdlKey = "Property Type";

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void Update([NotNull] IList<CodeWithMappingOptionsModel> source, JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, Jurisdiction jurisdiction)
        {
            if (!source.Any())
            {
                return;
            }

            foreach (var item in source)
            {
                if (string.IsNullOrEmpty(item.Options.SelectedValue?.Key))
                {
                    continue;
                }

                if (item.Code == Constants.Dataload.EmptyCodeMarker)
                {
                    item.Code = "";
                }

                if (jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Any(x => x.TheirCode == item.Code))
                {
                    continue;
                }

                var propertyType = PropertyAccountType.GetFor(item.Options.SelectedValue.Key);
                if (propertyType is null)
                {
                    continue;
                }

                jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Add(new DataloadMappingCode
                {
                    TheirCode = item.Code,
                    OurCode = propertyType.DataloadFileCode,
                    JurisdictionKey = jurisdiction.Key,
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