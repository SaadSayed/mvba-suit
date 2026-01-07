using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class AddTractParties : RequestHandler<AddTractParties.Request, int>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddTractParties(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public int Exec(Tract tract, Case @case, Party[] partiesBefore)
        {
            _mediator.Send(new ConvertToPartiesAction.Request(tract)).Result
                .ForEach(@case.Parties.Add);

            var partiesAfter = @case.Parties.ToArray();
            if (partiesAfter.Length - partiesBefore.Length == 0)
            {
                return 0;
            }

            _mediator.SaveToSqlServer(@case);
            if (!@case.ArePlaintiffsLocked)
            {
                return 0;
            }

            var newParties = partiesAfter.Except(partiesBefore);
            var newPlaintiffCount = newParties.Count(x => x.PartyType == SuitCaseEntityType.Plaintiff);

            return newPlaintiffCount;
        }

        protected override int Handle(Request request)
        {
            return Exec(
                request.Tract,
                request.Case,
                request.PartiesBefore);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<int>
        {
            public Request(Tract tract, Case @case, Party[] partiesBefore)
            {
                Tract = tract;
                Case = @case;
                PartiesBefore = partiesBefore;
            }

            public Tract Tract { get; }
            public Case Case { get; }
            public Party[] PartiesBefore { get; }
        }
    }
}