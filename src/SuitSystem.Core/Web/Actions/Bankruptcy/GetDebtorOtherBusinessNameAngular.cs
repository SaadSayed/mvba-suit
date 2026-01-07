using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetDebtorOtherBusinessNameAngular : RequestHandler<GetDebtorOtherBusinessNameAngular.Request, DebtorOtherBusinessNameAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDebtorOtherBusinessNameAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static DebtorOtherBusinessNameAngularModel GetModel(BankruptcyCase bankruptcyCase)
        {
            var model = new DebtorOtherBusinessNameAngularModel
            {
                BankruptcyCaseId = bankruptcyCase.Id,
                DBAs = bankruptcyCase.OtherBusinessNames.Where(y => y.NameType == AlternateBusinessNameType.DBA).Select(y => y.Name).Join("\n"),
                FDBAs = bankruptcyCase.OtherBusinessNames.Where(y => y.NameType == AlternateBusinessNameType.FDBA).Select(y => y.Name).Join("\n")
            };
            return model;
        }

        protected override DebtorOtherBusinessNameAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DebtorOtherBusinessNameAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.DebtorOtherBusinessNameId); // checked
            return GetModel(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DebtorOtherBusinessNameAngularModel>
        {
            public Request(string debtorOtherBusinessNameId)
            {
                DebtorOtherBusinessNameId = debtorOtherBusinessNameId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string DebtorOtherBusinessNameId { get; }
        }
    }
}