using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyCaseByIdAngular : RequestHandler<DeleteBankruptcyCaseByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyCaseByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(BankruptcyCase bankruptcyCase)
        {
            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            var currentDate = _mediator.CurrentDateTime();
            var bankruptcyLastActions = bankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Select(x => GetBankruptcyLastAction(currentDate, bankruptcyCase, user, x));
            _saveService.ExecuteNonQuery(new DeleteBankruptcyCaseNonQuery(bankruptcyCase.Id));
            _mediator.Send(new QueueBankruptcyLastActionUpdate.Request(user.LoginName, bankruptcyLastActions)).Wait();
            return Alert.Success("Bankruptcy was deleted.");
        }

        // ReSharper disable SuggestBaseTypeForParameter
        private static BankruptcyLastAction GetBankruptcyLastAction(DateTime currentDate, BankruptcyCase @case, User user, BankruptcyPropertyAccount x)
            // ReSharper restore SuggestBaseTypeForParameter
        {
            return new BankruptcyLastAction
            {
                PropertyAccountHistory = new PropertyAccountHistory
                {
                    CreateDate = currentDate,
                    EventDate = currentDate,
                    TypeCode = CreateDeleteBankruptcyPropertyAccountLastAction.TypeCode,
                    Description = string.Format(BankruptcyCaseEventType.CaseDeleted.LastActionMessageFormat, @case.CaseNumber),
                    User = user.Key
                },
                EnterprisePropertyAccountId = x.EnterprisePropertyAccountId,
                SendLastAction = true,
                BankruptcyCaseNumber = null
            };
        }

        protected override Alert Handle(Request request)
        {
            if (!_mediator.CurrentUserPermissions().IsAdmin)
            {
                return Alert.Failure("You do not have permission to delete Bankruptcies.");
            }
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Delete(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}