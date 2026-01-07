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
    public sealed class UpdateBankruptcyDebtorReact : RequestHandler<UpdateBankruptcyDebtorReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyDebtorReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> Update(Request request)
        {
            var result = _mediator.Send(new UpdateBankruptcyParticipantReact.Request
            {
                AKAs = request.AKAs,
                Address = request.Address,
                CorporateTaxId = request.CorporateTaxId,
                CustomParticipantType = null,
                Email = null,
                FKAs = request.FKAs,
                Fax = null,
                Id = request.Id,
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

            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyParticipantReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string Id { get; set; } = "";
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