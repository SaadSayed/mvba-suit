using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class MarkMultipleAccountsReturnedAngular : RequestHandler<MarkMultipleAccountsReturnedAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkMultipleAccountsReturnedAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Mark(string returnDateStr, IList<string> enterprisePropertyAccountIds)
        {
            var (returnDate, returnDateAlert) = returnDateStr.TryGetDateOrAlert("Return Date");
            if (returnDate is null)
            {
                return returnDateAlert;
            }

            enterprisePropertyAccountIds
                .Select(oneOffPropertyAccountId => _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(oneOffPropertyAccountId)).Result)
                .Where(x => !(x is null))
                .ForEach(x => _mediator.Send(new MarkAccountReturned.Request(returnDate.Value, x)).Wait());

            var results = enterprisePropertyAccountIds
                .Select(epaId => _mediator.TryGetEnterprisePropertyAccount(epaId))
                .Where(x => !(x is null))
                .Select(x => _mediator.Send(new MarkAccountReturned.Request(returnDate.Value, x)).Result)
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
                resultTexts.Add(warningCount + " " + warningCount.ChooseSingularOrPlural("account", "accounts") + " already had a return date");
            }

            if (counts.TryGetValue(Alert.SuccessAlertType, out var successCount))
            {
                resultTexts.Add(successCount + " " + successCount.ChooseSingularOrPlural("return", "returns") + " added successfully. It may take a few moments for the " + results.ChooseSingularOrPlural("change", "changes") + " to be reflected in search results.");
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
            return Mark(request.ReturnDate, request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            // ReSharper disable once EmptyConstructor
            public Request()
            {
                // exists so json can map to this object when the controller action is called
            }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string ReturnDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        }
    }
}