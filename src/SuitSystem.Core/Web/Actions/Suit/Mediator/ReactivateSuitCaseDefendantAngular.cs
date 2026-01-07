using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ReactivateSuitCaseDefendantAngular : RequestHandler<ReactivateSuitCaseDefendantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateSuitCaseDefendantAngular(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private Alert Reactivate(Defendant defendant)
        {
            var @case = defendant.Case;
            if (@case.ActiveDefendants.Any(x => x.Name == defendant.Name && x.Information == defendant.Information && x.Alias == defendant.Alias && AddressWithCountryAndCounty.Equals(x.ServiceAddress, defendant.ServiceAddress)))
            {
                return Alert.Failure("Defendant with same Name, Information, Alias and Service Address combination already exists in the list of active defendants");
            }

            defendant.Inactive = false;
            defendant.ServiceAddress = defendant.GetNonNullServiceAddress();
            _repository.SaveOrUpdate(defendant);

            @case.Defendants.NormalizeDisplayOrderNumbers();
            return Alert.Success("Defendant was successfully reactivated");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var defendant = _mediator.GetDefendant(request.Id); // checked

            return Reactivate(defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Defendant))]
            public string Id { get; set; } = "";
        }
    }
}