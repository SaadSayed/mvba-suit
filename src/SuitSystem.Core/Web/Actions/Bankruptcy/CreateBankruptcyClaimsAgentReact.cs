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
    public sealed class CreateBankruptcyClaimsAgentReact : RequestHandler<CreateBankruptcyClaimsAgentReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyClaimsAgentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> Create(Request request)
        {
            var result = _mediator.Send(new CreateBankruptcyParticipantReact.Request
            {
                AKAs = null,
                Address = request.Address,
                BankruptcyCaseId = request.BankruptcyCaseId,
                CorporateTaxId = null,
                Email = request.Email,
                FKAs = null,
                Fax = request.Fax,
                IsProSe = false,
                LinkedAttorneys = request.LinkedAttorneys,
                Name = request.Name,
                ParticipantType = BankruptcyParticipantType.ClaimsAgent.Key,
                Phone = request.Phone,
                ServiceTypeKey = request.ServiceTypeKey,
                Ssn = null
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
            public string Email { get; set; }
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
            [TsNull]
            public string ServiceTypeKey { get; set; }
            [TsNull]
            public IList<string> LinkedAttorneys { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
        }
    }
}