using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonServicePartyListItemModel : RequestHandler<ConvertToCommonServicePartyListItemModel.Request, CommonServicePartyListItemModel>
    {
        private static CommonServicePartyListItemModel Convert(CommonServiceParty source)
        {
            var commonServicePartysModel = new CommonServicePartyListItemModel
            {
                Id = source.Id.ToString(),
                Name = source.Description,
                Address = source.ServiceAddress.FormatUsingCommaSeparator() ?? "",
                Selected = false
            };
            return commonServicePartysModel;
        }

        protected override CommonServicePartyListItemModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonServicePartyListItemModel>
        {
            public Request(CommonServiceParty source)
            {
                Source = source;
            }

            public CommonServiceParty Source { get; }
        }
    }
}