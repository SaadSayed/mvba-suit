using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertAddressToString : RequestHandler<ConvertAddressToString.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertAddressToString(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Convert(Address address, string separator)
        {
            var domainAddress = _mediator.Send(new ConvertMessageAddressToDomainAddress.Request(address)).Result;
            var forDisplay = _mediator.Send(new ConvertToAddressLabelAction.Request(domainAddress, null)).Result.FormatUsingSeparator(separator, true);
            return forDisplay;
        }

        protected override string Handle(Request request)
        {
            return Convert(request.Address, request.Separator);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(Address address, string separator = "\n")
            {
                Address = address;
                Separator = separator;
            }

            public Address Address { get; }
            public string Separator { get; }
        }
    }
}