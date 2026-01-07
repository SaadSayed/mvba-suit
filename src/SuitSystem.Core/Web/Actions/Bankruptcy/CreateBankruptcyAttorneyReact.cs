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
    public sealed class CreateBankruptcyAttorneyReact : RequestHandler<CreateBankruptcyAttorneyReact.Request, ReactResponseModel<BankruptcyAttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyAttorneyReactModel> Save(BankruptcyCase bankruptcyCase, IHavePopulateBankruptcyAttorneyFieldsReact request)
        {
            var bankruptcyAttorney = new BankruptcyAttorney();

            var populateAlert = _mediator.Send(new PopulateBankruptcyAttorneyReact.Request(request, bankruptcyAttorney)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyAttorneyReactModel>(null, populateAlert);
            }

            bankruptcyCase.Attorneys.Add(bankruptcyAttorney);

            var alert = _mediator.SaveToSqlServer(bankruptcyAttorney);
            if (alert.IsSuccess())
            {
                // have to do this because the link from attorney to represented parties is inverse
                foreach (var participant in bankruptcyCase.Participants)
                {
                    _mediator.SaveToSqlServer(participant);
                }
            }
            var model = _mediator.Send(new ConvertToBankruptcyAttorneyReactModel.Request(bankruptcyAttorney)).Result;
            alert = alert.ToAlert("Bankruptcy Attorney was successfully created.");
            return new ReactResponseModel<BankruptcyAttorneyReactModel>(model, alert);
        }

        protected override ReactResponseModel<BankruptcyAttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyAttorneyReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Save(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyAttorneyReactModel>>, IHavePopulateBankruptcyAttorneyFieldsReact
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string FirmName { get; set; }
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
            [TsNull]
            public string ServiceTypeKey { get; set; }
            [TsNull]
            public IList<string> LinkedParticipants { get; set; }
        }
    }
}