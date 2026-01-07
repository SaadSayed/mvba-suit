using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyDebtorReact : RequestHandler<CreateBankruptcyDebtorReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyDebtorReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> Create(Request request)
        {
            var result = _mediator.Send(new CreateBankruptcyParticipantReact.Request
            {
                Address = request.Address,
                AKAs = request.AKAs,
                BankruptcyCaseId = request.BankruptcyCaseId,
                CorporateTaxId = request.CorporateTaxId,
                Email = null,
                Fax = null,
                FKAs = request.FKAs,
                IsProSe = request.IsProSe,
                LinkedAttorneys = request.LinkedAttorneys,
                Name = request.Name,
                ParticipantType = BankruptcyParticipantType.Debtor.Key,
                Phone = null,
                ServiceTypeKey = null,
                Ssn = request.Ssn
            }).Result;

            return result;
        }

        protected override ReactResponseModel<BankruptcyParticipantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>(null, alert);
            }
            return Create(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyParticipantReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Ssn { get; set; }
            [TsNull]
            public string CorporateTaxId { get; set; }
            [TsNull]
            public IList<string> AKAs { get; set; }
            [TsNull]
            public IList<string> FKAs { get; set; }
            public bool IsProSe { get; set; }
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
            [TsNull]
            public IList<string> LinkedAttorneys { get; set; }
        }
    }
}