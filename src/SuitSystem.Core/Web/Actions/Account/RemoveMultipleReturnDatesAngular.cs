using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Account.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class RemoveMultipleReturnDatesAngular : RequestHandler<RemoveMultipleReturnDatesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveMultipleReturnDatesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(IList<string> enterprisePropertyAccountIds)
        {
            enterprisePropertyAccountIds
                .Select(oneOffPropertyAccountId => _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(oneOffPropertyAccountId)).Result)
                .Where(x => !(x is null))
                .ForEach(x => _mediator.Send(new RemoveReturnDateFromAccount.Request
                {
                    OneOffEnterprisePropertyAccount = x
                }).Wait());

            var results = enterprisePropertyAccountIds
                .Select(epaId => _mediator.TryGetEnterprisePropertyAccount(epaId))
                .Where(x => !(x is null))
                .Select(x => _mediator.Send(new RemoveReturnDateFromAccount.Request
                {
                    EnterprisePropertyAccount = x
                }).Result)
                .ToList();

            var counts = results
                .GroupBy(x => x.Type)
                .ToDictionary(x => x.Key, x => x.Count());

            var resultTexts = new List<string>();
            if (counts.TryGetValue(Alert.ErrorAlertType, out var errorCount))
            {
                resultTexts.Add(errorCount + " " + errorCount.ChooseSingularOrPlural("return", "returns") + " failed");
            }

            if (counts.TryGetValue(Alert.WarningAlertType, out var warningCount))
            {
                resultTexts.Add(warningCount + " " + warningCount.ChooseSingularOrPlural("account", "accounts") + " already had no return date");
            }

            if (counts.TryGetValue(Alert.SuccessAlertType, out var successCount))
            {
                resultTexts.Add(successCount + " return " + successCount.ChooseSingularOrPlural("date", "dates") + " removed successfully. It may take a few moments for the " + results.ChooseSingularOrPlural("change", "changes") + " to be reflected in search results.");
            }

            var message = resultTexts.CombineAsEnglishSentence();

            if (warningCount > 0 || errorCount > 0)
            {
                if (successCount == 0 && warningCount == 0)
                {
                    return Alert.Failure(message);
                }

                return Alert.Warning(message);
            }

            return Alert.Success(message);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Remove(request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        }
    }
}