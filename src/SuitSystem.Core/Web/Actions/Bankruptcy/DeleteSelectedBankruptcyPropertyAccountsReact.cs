using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteSelectedBankruptcyPropertyAccountsReact : RequestHandler<DeleteSelectedBankruptcyPropertyAccountsReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedBankruptcyPropertyAccountsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(IList<string> bankruptcyPropertyAccountIds, bool requestAdminApprovedDeleteKnowingThereAreClaims)
        {
            foreach(var id in bankruptcyPropertyAccountIds)
            {
                var alert = _mediator.Send(new DeleteBankruptcyPropertyAccountByIdReact.Request(id, requestAdminApprovedDeleteKnowingThereAreClaims)).Result;
                if (!alert.IsSuccess())
                {
                    return alert;
                }
            }

            return Alert.Empty().BuildAlert<BankruptcyPropertyAccount>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Delete(request.Ids, request.AdminApprovedDeleteKnowingThereAreClaims);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public IList<string> Ids { get; set; } = new List<string>();
            public bool AdminApprovedDeleteKnowingThereAreClaims { get; set; } = false;
        }
    }
}