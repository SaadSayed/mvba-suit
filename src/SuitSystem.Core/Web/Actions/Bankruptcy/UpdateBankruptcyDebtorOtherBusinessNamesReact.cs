using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyDebtorOtherBusinessNamesReact : RequestHandler<UpdateBankruptcyDebtorOtherBusinessNamesReact.Request, ReactResponseModel<DebtorOtherBusinessNamesReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyDebtorOtherBusinessNamesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<DebtorOtherBusinessNamesReactModel> Save(BankruptcyCase bankruptcyCase, ICollection<string> requestDBAs, ICollection<string> requestFDBAs)
        {

            _mediator.Send(new UpdateDebtorOtherBusinessNames.Request(bankruptcyCase, requestDBAs, requestFDBAs)).Wait();

            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            foreach (var alternateBusinessName in bankruptcyCase.OtherBusinessNames)
            {
                _mediator.SaveToSqlServer(alternateBusinessName);
            }

            var result = _mediator.Send(new GetDebtorOtherBusinessNamesReact.Request(bankruptcyCase.Id.ToString())).Result;
             result.Alert = notification.ToAlert("Other Business names were successfully saved.");
             return result;
        }

        protected override ReactResponseModel<DebtorOtherBusinessNamesReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<DebtorOtherBusinessNamesReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Save(bankruptcyCase, request.DBAs, request.FDBAs);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<DebtorOtherBusinessNamesReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNull, CanBeNull]
            public IList<string> DBAs { get; set; }
            [TsNull, CanBeNull]
            public IList<string> FDBAs { get; set; }
        }
    }
}