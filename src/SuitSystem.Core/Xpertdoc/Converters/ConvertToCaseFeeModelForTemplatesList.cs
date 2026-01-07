using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToCaseFeeModelForTemplatesList : RequestHandler<ConvertToCaseFeeModelForTemplatesList.Request, IReadOnlyList<CaseFeeModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public ConvertToCaseFeeModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<IReadOnlyList<CaseFeeModelForTemplates>>
		{
			public IEnumerable<CaseFee> Source { get; }
			public bool NonPaidOnly { get; }

			public Request(IEnumerable<CaseFee> source, bool nonPaidOnly = false)
			{
				Source = source;
				NonPaidOnly = nonPaidOnly;
			}
		}

		private IReadOnlyList<CaseFeeModelForTemplates> Convert(IEnumerable<CaseFee> source)
		{
			return source
				.Select(x=>_mediator.Send(new ConvertToCaseFeeModelForTemplates.Request(x)).Result)
				.ToList();
		}

		private IReadOnlyList<CaseFeeModelForTemplates> ConvertNonPaid(IEnumerable<CaseFee> source)
		{
			return source
				.Where(x => !x.Paid)
				.Select(x => _mediator.Send(new ConvertToCaseFeeModelForTemplates.Request(x)).Result)
				.ToList();
		}

		protected override IReadOnlyList<CaseFeeModelForTemplates> Handle(Request request)
		{
			if (request.NonPaidOnly)
			{
				return ConvertNonPaid(request.Source);
			}

			return Convert(request.Source);
		}
	}
}