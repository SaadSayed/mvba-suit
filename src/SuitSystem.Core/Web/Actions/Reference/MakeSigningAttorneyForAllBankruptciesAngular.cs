using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class MakeSigningAttorneyForAllBankruptciesAngular : RequestHandler<MakeSigningAttorneyForAllBankruptciesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public MakeSigningAttorneyForAllBankruptciesAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private void MakeDefault(Attorney attorney)
        {
            var attorneys = _mediator.GetAllAttorneys()
                .Where(x => x.IsDefaultBankruptcyAttorney)
                .Where(x => x.Id != attorney.Id)
                .ToList();
            foreach (var prevDefaultAttorney in attorneys)
            {
                prevDefaultAttorney.IsDefaultBankruptcyAttorney = false;
                _mediator.SaveToSqlServer(prevDefaultAttorney);
            }

            attorney.IsDefaultBankruptcyAttorney = true;
            _mediator.SaveToSqlServer(attorney);
            _saveService.ExecuteNonQuery(new ReplaceSigningAttorneyOnAllBankruptcies(attorney.Id));
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var attorney = _mediator.GetAttorney(request.Id); // checked

            MakeDefault(attorney);
            return Alert.Success("Done.");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeKey)]
            public string Id { get; set; } = "";
        }
    }
}