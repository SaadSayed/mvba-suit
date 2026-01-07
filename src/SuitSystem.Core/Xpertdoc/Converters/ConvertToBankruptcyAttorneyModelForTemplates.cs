using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToBankruptcyAttorneyModelForTemplates : RequestHandler<ConvertToBankruptcyAttorneyModelForTemplates.Request, BankruptcyAttorneyModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToBankruptcyAttorneyModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyAttorneyModelForTemplates>
		{
			public Domain.BankruptcyAttorney Source { get; }

			public Request(Domain.BankruptcyAttorney source)
			{
				Source = source;
			}
		}

		private BankruptcyAttorneyModelForTemplates Convert(Domain.BankruptcyAttorney source)
		{
			var attorney = source.MapTo<BankruptcyAttorneyModelForTemplates>();
			var address = source.IsProSe ? source.RepresentedParties.First().Address : source.Address;
			var name = source.IsProSe ? source.RepresentedParties.First().Name + ", Pro Se" : source.Name;
			attorney.Name = name;
			attorney.Address = _mediator.ToContactDetails(address);
			attorney.FormattedAddress = _mediator.ToContactDetails(address).FormatUsingSeparator(", ");
			return attorney;
		}

		protected override BankruptcyAttorneyModelForTemplates Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}