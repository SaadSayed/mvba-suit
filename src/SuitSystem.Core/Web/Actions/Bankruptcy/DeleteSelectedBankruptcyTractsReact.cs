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
    public sealed class DeleteSelectedBankruptcyTractsReact : RequestHandler<DeleteSelectedBankruptcyTractsReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedBankruptcyTractsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(IList<string> bankruptcyTractIds, bool adminApprovedDeleteKnowingThereAreClaims)
        {
            foreach (var id in bankruptcyTractIds)
            {
                var alert = _mediator.Send(new DeleteBankruptcyTractByIdReact.Request(id, adminApprovedDeleteKnowingThereAreClaims)).Result;
                if (!alert.IsSuccess())
                {
                    return alert;
                }
            }

            return Alert.Empty().BuildAlert<BankruptcyTract>(Operation.Delete);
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
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public IList<string> Ids { get; set; } = new List<string>();

            public bool AdminApprovedDeleteKnowingThereAreClaims { get; set; } = false;
        }
    }
}