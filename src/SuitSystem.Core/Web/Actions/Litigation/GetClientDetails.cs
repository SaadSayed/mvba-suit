using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Litigation
{
    [UsedImplicitly]
    public sealed class GetClientDetails : RequestHandler<GetClientDetails.Request, ReactResponseModel<ClientDetailsModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetClientDetails(IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<ClientDetailsModel> Convert(string key)
        {
            if (key is null)
            {
                return new ReactResponseModel<ClientDetailsModel>();
            }

            var client = _mediator.GetJurisdiction(key);
            var clientDetailsModel = new ClientDetailsModel
            {
                ClientName = client.LitigationClientName,
                ClientPhone = client.Phone?.ToString(),
                ClientMailingAddress = client.MailingAddress?.ToInlineAddress()
            };
            return new ReactResponseModel<ClientDetailsModel>(clientDetailsModel, Alert.Success(""));
        }

        protected override ReactResponseModel<ClientDetailsModel> Handle(Request request)
        {
            return Convert(request.Key);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<ClientDetailsModel>>
        {
            public Request(string key)
            {
                Key = key;
            }

            public string Key { get; }
        }
    }
}