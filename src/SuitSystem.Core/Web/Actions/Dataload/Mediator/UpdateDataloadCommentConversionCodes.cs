using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateDataloadCommentConversionCodes : RequestHandler<UpdateDataloadCommentConversionCodes.Request>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static readonly string DdlKey = "Comment";

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void Update(IEnumerable<CodeWithMappingOptionsModel> source, JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, Jurisdiction jurisdiction)
        {
            var items = source.Where(x => !(x.Options.SelectedValue is null) && x.Options.SelectedValue.Key == DdlKey).ToList();
            if (!items.Any())
            {
                return;
            }

            foreach (var item in items)
            {
                if (jurisdictionDataloadMappingCodes.CommentMappingCodes.Any(x => x.TheirCode == item.Code))
                {
                    continue;
                }

                if (item.Code == Constants.Dataload.EmptyCodeMarker)
                {
                    item.Code = "";
                }

                var ignore = item.Ignore;

                jurisdictionDataloadMappingCodes.CommentMappingCodes.Add(new DataloadMappingCode
                {
                    TheirCode = item.Code,
                    OurCode = item.Text ?? "",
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