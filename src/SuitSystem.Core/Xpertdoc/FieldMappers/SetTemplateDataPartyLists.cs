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
	public sealed class SetTemplateDataPartyLists : RequestHandler<SetTemplateDataPartyLists.Request>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public SetTemplateDataPartyLists(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		protected override void Handle(Request request)
		{
			var parties = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(request.Case.Parties)).Result;
			request.Destination.Parties = parties;
			request.Destination.PartiesExcludingPotentialIntervenors = parties.Where(x => !x.IsIntervenor || x.IsActualIntervenor).ToList();
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public IHavePartyLists Destination { get; }
            public Case Case { get; }

            public Request(IHavePartyLists destination, Case source)
            {
                Destination = destination;
                Case = source;
            }
        }
    }
}