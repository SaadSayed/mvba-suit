using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateDebtorOtherBusinessNamesAngular : RequestHandler<UpdateDebtorOtherBusinessNamesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateDebtorOtherBusinessNamesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save([NotNull] BankruptcyCase bankruptcyCase, [CanBeNull] string requestDBAs, [CanBeNull] string requestFDBAs)
        {
            var dbas = requestDBAs is null ? new List<string>() : requestDBAs.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0).Distinct().ToList();
            var fdbas = requestFDBAs is null ? new List<string>() : requestFDBAs.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0).Distinct().ToList();

            _mediator.Send(new UpdateDebtorOtherBusinessNames.Request(bankruptcyCase, dbas, fdbas)).Wait();

            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            foreach (var alternateBusinessName in bankruptcyCase.OtherBusinessNames)
            {
                _mediator.SaveToSqlServer(alternateBusinessName);
            }

            return notification.ToAlert("Other Business names were successfully updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Save(bankruptcyCase, request.DBAs, request.FDBAs);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNull, CanBeNull]
            public string DBAs { get; set; }
            [TsNull, CanBeNull]
            public string FDBAs { get; set; }
        }
    }
}