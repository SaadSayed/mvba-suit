using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[UsedImplicitly]
	public sealed class ConvertToAddressLabel : RequestHandler<ConvertToAddressLabel.Request, AddressLabel>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToAddressLabel(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<AddressLabel>
		{
			[CanBeNull]
			public string Name { get; }
			[CanBeNull]
            public Address Source { get; }

			public Request([CanBeNull] string name, [CanBeNull] Address source)
			{
				Name = name;
				Source = source;
			}
		}

		private AddressLabel Convert(string name, [CanBeNull] Address source)
		{
			var addressLabel = new AddressLabel
			{
				Address = _mediator.Send(new ConvertToContactDetails.Request(source)).Result,
				HasCompany = false,
				HasInfo = false,
				HasName = !string.IsNullOrEmpty(name),
				Name = name
			};
			return addressLabel;
		}

		protected override AddressLabel Handle(Request request)
		{
			return Convert(request.Name, request.Source);
		}
	}
}