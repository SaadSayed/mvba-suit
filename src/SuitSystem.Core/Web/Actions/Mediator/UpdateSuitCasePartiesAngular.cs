using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateSuitCasePartiesAngular : RequestHandler<UpdateSuitCasePartiesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitCasePartiesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(Case @case)
        {
            var partiesBefore = @case.Parties.ToArray();

            foreach (var tract in @case.ActiveTracts)
            {
                _mediator.Send(new ConvertToPartiesAction.Request(tract)).Result
                    .ForEach(@case.Parties.Add);
            }

            var partiesAfter = @case.Parties.ToArray();
            if (partiesAfter.Length - partiesBefore.Length > 0)
            {
                _mediator.SaveToSqlServer(@case);
            }

            var newParties = partiesAfter.Except(partiesBefore);
            var newPlaintiffCount = newParties.Count(x => x.PartyType == SuitCaseEntityType.Plaintiff);

            if (newPlaintiffCount == 0)
            {
                return Alert.Success("No new Plaintiff has been added to the case");
            }

            if (newPlaintiffCount == 1)
            {
                return Alert.Success($"{newPlaintiffCount} has been added to the case");
            }

            return Alert.Success($"{newPlaintiffCount} have been added to the case");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            return Update(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
        }
    }
}