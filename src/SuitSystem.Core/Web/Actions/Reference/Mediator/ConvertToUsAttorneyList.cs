using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToUsAttorneyList : RequestHandler<ConvertToUsAttorneyList.Request, USAttorneyListItemModel>
    {
        private static USAttorneyListItemModel Convert(USAttorney source)
        {
            var federalAttorneysModel = new USAttorneyListItemModel
            {
                Id = source.Id.ToString(),
                Address = source.Address.FormatUsingCommaSeparator() ?? "",
                Court = source.District + " District " + source.Division + " Division",
                Selected = false
            };
            return federalAttorneysModel;
        }

        protected override USAttorneyListItemModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<USAttorneyListItemModel>
        {
            public Request([NotNull] USAttorney source)
            {
                Source = source;
            }

            [NotNull]
            public USAttorney Source { get; }
        }
    }
}