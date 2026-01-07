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
    public sealed class SplitBankruptcyTractsAngular : RequestHandler<SplitBankruptcyTractsAngular.Request, SplitTractListAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SplitBankruptcyTractsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SplitTractListAngularModel Split(BankruptcyTract bankruptcyTract, List<int> bankruptcyPropertyAccountIds)
        {
            var notification = _mediator.Send(new SplitBankruptcyTractAngular.Request(bankruptcyTract, bankruptcyPropertyAccountIds)).Result;
            if (!notification.Item2.IsValid)
            {
                return new SplitTractListAngularModel
                {
                    Alert = notification.Item2.ToAlert()
                };
            }

            var response = notification.Item1;
            response.Alert = Alert.Success("Bankruptcy Tract was successfully split.");
            return response;

        }

        protected override SplitTractListAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SplitTractListAngularModel
                {
                    Alert = alert
                };
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            var bankruptcyPropertyAccountIds = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(id); // checked
                bankruptcyPropertyAccountIds.Add(bankruptcyPropertyAccount.Id);
            }

            return Split(bankruptcyTract, bankruptcyPropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SplitTractListAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
        }
    }
}