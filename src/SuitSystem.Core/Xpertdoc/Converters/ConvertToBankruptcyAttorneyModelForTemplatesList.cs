using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToBankruptcyAttorneyModelForTemplatesList : RequestHandler<ConvertToBankruptcyAttorneyModelForTemplatesList.Request, IList<BankruptcyAttorneyModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToBankruptcyAttorneyModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<IList<BankruptcyAttorneyModelForTemplates>>
		{
			[NotNull]
			public BankruptcyCase BankruptcyCase { get; }

			public Request([NotNull] BankruptcyCase bankruptcyCase)
			{
				BankruptcyCase = bankruptcyCase;
			}
		}

		private List<BankruptcyAttorneyModelForTemplates> Convert(BankruptcyCase @case)
		{
			var attorneyList = @case.Attorneys.Select(attorney => _mediator.Send(new ConvertToBankruptcyAttorneyModelForTemplates.Request(attorney)).Result).ToList();

			return attorneyList;
		}

		protected override IList<BankruptcyAttorneyModelForTemplates> Handle(Request request)
		{
			return Convert(request.BankruptcyCase);
		}
	}
}