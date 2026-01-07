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
	public sealed class SetTemplateDataIntervenors : RequestHandler<SetTemplateDataIntervenors.Request>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public SetTemplateDataIntervenors(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		protected override void Handle(Request request)
		{
			var parties = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(request.Case.Parties)).Result;
			var intervenors = parties.Where(x => x.IsIntervenor).ToList();
			request.Destination.Intervenors = intervenors;
			var actualIntervenors = intervenors.Where(x => x.IsActualIntervenor).ToList();
			request.Destination.ActualIntervenors = actualIntervenors;
			var potentialIntervenors = intervenors.Where(x => !x.IsActualIntervenor).ToList();
			request.Destination.PotentialIntervenors = potentialIntervenors;
			var mvbaIntervenors = intervenors.Where(x => x.IsClient).ToList();
			request.Destination.MvbaIntervenors = mvbaIntervenors;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public IHaveIntervenorLists Destination { get; }
            public Case Case { get; }

            public Request(IHaveIntervenorLists destination, Case @case)
            {
                Destination = destination;
                Case = @case;
            }
        }
    }
}