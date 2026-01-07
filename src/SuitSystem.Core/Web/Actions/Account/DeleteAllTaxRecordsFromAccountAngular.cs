using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class DeleteAllTaxRecordsFromAccountAngular : RequestHandler<DeleteAllTaxRecordsFromAccountAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteAllTaxRecordsFromAccountAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert DeleteAllTaxes(EnterprisePropertyAccount enterprisePropertyAccount)
        {
            if (enterprisePropertyAccount.TaxRecords.Any())
            {
                var currentDateTime = _mediator.CurrentDateTime();
                var currentUser = _mediator.CurrentUser();

                enterprisePropertyAccount.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
                    User = currentUser.LoginName,
                    Description = "Deleted all tax records."
                });

                enterprisePropertyAccount.TaxRecords.Clear();
                _ravenDbSaveService.Save(enterprisePropertyAccount);
            }

            return Alert.Success("Deleted all taxes successfully.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            return DeleteAllTaxes(enterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
        }
    }
}