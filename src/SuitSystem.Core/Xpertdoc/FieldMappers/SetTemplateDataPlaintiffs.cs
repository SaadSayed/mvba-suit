using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class SetTemplateDataPlaintiffs : RequestHandler<SetTemplateDataPlaintiffs.Request>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public SetTemplateDataPlaintiffs(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		protected override void Handle(Request request)
		{
			var parties = request.Destination.Parties ?? _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(request.Case.Parties)).Result;
			if (request.Destination.Parties is null)
			{
				request.Destination.Parties = parties;
			}
			var plaintiffs = parties.Where(x => x.IsPlaintiff).ToList();
			request.Destination.Plaintiffs = plaintiffs;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public IHaveParties Destination { get; }
            public Case Case { get; }

            public Request(IHaveParties destination, Case @case)
            {
                Destination = destination;
                Case = @case;
            }
        }
    }
}