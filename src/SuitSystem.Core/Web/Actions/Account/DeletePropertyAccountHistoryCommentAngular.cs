using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class DeletePropertyAccountHistoryCommentAngular : RequestHandler<DeletePropertyAccountHistoryCommentAngular.Request, Alert>
    {
        public const string TheCommentWasDeletedMessage = "The comment was deleted.";

        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeletePropertyAccountHistoryCommentAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Delete(EnterprisePropertyAccount enterprisePropertyAccount, int hash)
        {
            var match = enterprisePropertyAccount.History.FirstOrDefault(x => x.Hash == hash);

            if (match is null)
            {
                return Alert.Success(TheCommentWasDeletedMessage); // apparently
            }

            match.DeletedDate = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            match.DeletingUser = _mediator.CurrentUser().LoginName;

            _ravenDbSaveService.Save(enterprisePropertyAccount);
            return Alert.Success(TheCommentWasDeletedMessage);

        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId); // checked
            return Delete(enterprisePropertyAccount, request.Hash);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request()
            {
                // for JSON mapping in controller action
            }

            public Request(string enterprisePropertyAccountId, int hash)
            {
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
                Hash = hash;
            }

            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            public int Hash { get; set; }
        }
    }
}