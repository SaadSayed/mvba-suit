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
    public sealed class GetDebtorOtherBusinessNamesReact : RequestHandler<GetDebtorOtherBusinessNamesReact.Request, ReactResponseModel<DebtorOtherBusinessNamesReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDebtorOtherBusinessNamesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ReactResponseModel<DebtorOtherBusinessNamesReactModel> GetModel(BankruptcyCase bankruptcyCase)
        {
            var model = new DebtorOtherBusinessNamesReactModel
            {
                BankruptcyCaseId = bankruptcyCase.Id.ToString(),
                DBAs = bankruptcyCase.OtherBusinessNames.Where(y => y.NameType == AlternateBusinessNameType.DBA).Select(y => y.Name).ToList(),
                FDBAs = bankruptcyCase.OtherBusinessNames.Where(y => y.NameType == AlternateBusinessNameType.FDBA).Select(y => y.Name).ToList()
            };
            return new ReactResponseModel<DebtorOtherBusinessNamesReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<DebtorOtherBusinessNamesReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<DebtorOtherBusinessNamesReactModel>
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return GetModel(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<DebtorOtherBusinessNamesReactModel>>
        {
            public Request([NotNull] string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}