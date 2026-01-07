using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToPartyModelForTemplatesList : RequestHandler<ConvertToPartyModelForTemplatesList.Request, IList<PartyModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToPartyModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<PartyModelForTemplates>>
		{
			[NotNull]
			public IEnumerable<Party> Source { get; }

			public Request([NotNull] IEnumerable<Party> source)
			{
				Source = source;
			}
		}

		private IList<PartyModelForTemplates> Convert(IEnumerable<Party> source)
		{
			var list = source
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x=>_mediator.Send(new ConvertToPartyModelForTemplates.Request(x)).Result)
				.ToList();
			return list;
		}

		protected override IList<PartyModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}