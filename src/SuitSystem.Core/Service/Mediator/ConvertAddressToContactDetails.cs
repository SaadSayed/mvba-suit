using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class ConvertAddressToContactDetails : RequestHandler<ConvertAddressToContactDetails.Request, ContactDetails>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertAddressToContactDetails(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<ContactDetails>
		{
			public Request(Address address)
			{
				Address = address;
			}

			public Address Address { get; }
		}

		protected override ContactDetails Handle(Request request)
		{
			return Convert(request.Address);
		}

		private ContactDetails Convert(Address item)
		{
			return _mediator.Send(new ConvertToContactDetails.Request(item)).Result;
		}

	}
}