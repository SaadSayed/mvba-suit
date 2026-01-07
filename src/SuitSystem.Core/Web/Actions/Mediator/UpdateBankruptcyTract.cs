using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyTract : RequestHandler<UpdateBankruptcyTract.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(Request request)
        {
            var bankruptcyTract = request.Tract;
            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseTract.Request(request, bankruptcyTract)).Result;
            if (!populateAlert.IsSuccess())
            {
                return populateAlert;
            }

            bankruptcyTract.DisplayOrderNumber = request.DisplayOrderNumber;
            var bankruptcyCase = bankruptcyTract.BankruptcyCase;
            bankruptcyCase.BankruptcyTracts.Add(bankruptcyTract);

            var notification = _mediator.SaveToSqlServer(bankruptcyTract);
            return notification.BuildAlert<BankruptcyTract>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveUpdateBankruptcyTractFields
        {
            public Request(BankruptcyTract tract, string accountNumber, string assessedName, string legalDescription, RequestUsAddressModel situsAddress, int displayOrderNumber, string propertyType)
            {
                Tract = tract;
                AccountNumber = accountNumber;
                AssessedName = assessedName;
                PropertyDescription = legalDescription;
                SitusAddress = situsAddress;
                DisplayOrderNumber = displayOrderNumber;
                PropertyTypeKey = propertyType;
            }

            public BankruptcyTract Tract { get; set; }
            [TsNotNull]
            public string AccountNumber { get; set; }
            [TsNull]
            public string AssessedName { get; set; }
            [TsNull]
            public string PropertyDescription { get; set; }
            [TsNull]
            public RequestUsAddressModel SitusAddress { get; set; }
            public int DisplayOrderNumber { get; set; }
            [TsNull]
            public string PropertyTypeKey { get; set; }
        }
    }
}