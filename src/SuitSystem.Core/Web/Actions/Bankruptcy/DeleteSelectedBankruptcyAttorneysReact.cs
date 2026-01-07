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
    public sealed class DeleteSelectedBankruptcyAttorneysReact : RequestHandler<DeleteSelectedBankruptcyAttorneysReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedBankruptcyAttorneysReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(IList<string> ids)
        {
            foreach (var id in ids)
            {
                var alert = _mediator.Send(new DeleteBankruptcyAttorneyByIdReact.Request(id)).Result;
                if (!alert.IsSuccess())
                {
                    return alert.BuildAlert<BankruptcyAttorney>(Operation.Delete);
                }
            }

            return Alert.Empty().BuildAlert<BankruptcyAttorney>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Delete(request.BankruptcyAttorneyIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyAttorney))]
            public IList<string> BankruptcyAttorneyIds { get; } = new List<string>();
        }
    }
}