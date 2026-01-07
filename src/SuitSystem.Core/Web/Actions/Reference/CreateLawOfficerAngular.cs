using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateLawOfficerAngular : RequestHandler<CreateLawOfficerAngular.Request, AngularResponseModel<LawOfficerAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateLawOfficerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<LawOfficerAngularModel> Save(IHaveCreateLawOfficerFieldsAngular request)
        {
            var lawOfficer = new LawOfficer();

            var populateAlert = _mediator.Send(new PopulateLawOfficerAngular.Request(lawOfficer, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<LawOfficerAngularModel>(null, populateAlert);
            }

            var lawOfficerType = LawOfficerType.GetFor(request.LawOfficerType.SelectedValue?.Key);

            int? precinctNumber = null;
            if (!string.IsNullOrEmpty(request.PrecinctNumber))
            {
                if (!int.TryParse(request.PrecinctNumber, out var pn))
                {
                    return new AngularResponseModel<LawOfficerAngularModel>(null, Alert.Failure("'" + request.PrecinctNumber + "' is not a valid precinct number."));
                }

                precinctNumber = pn;
            }

            var existing = _mediator.Send(new GetLawOfficerByCountyOfficerTypeAndPrecinctNumber.Request(lawOfficer.County, lawOfficerType, precinctNumber)).Result;
            if (!(existing is null) && existing.Id != lawOfficer.Id)
            {
                return new AngularResponseModel<LawOfficerAngularModel>(null, Alert.Failure("There is already a " + lawOfficerType + " in " + lawOfficer.County.Name + (precinctNumber is null ? "" : " precinct " + precinctNumber)));
            }

            lawOfficer.PrecinctNumber = precinctNumber;
            lawOfficer.LawOfficerType = lawOfficerType;

            var notification = _mediator.SaveToSqlServer(lawOfficer);
            var result = new AngularResponseModel<LawOfficerAngularModel>(null, null)
            {
                Alert = notification.BuildAlert<LawOfficer>(Operation.Save),
                Item = _mediator.Send(new ConvertToLawOfficerAngularModel.Request(lawOfficer)).Result
            };
            return result;
        }

        protected override AngularResponseModel<LawOfficerAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<LawOfficerAngularModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<LawOfficerAngularModel>>, IHaveCreateLawOfficerFieldsAngular
        {
            public AddressRequestModel Address { get; set; } = new AddressRequestModel();
            [TsNull]
            public string Comment { get; set; }
            [TsNull]
            public string ContactName { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId County { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull]
            public string DeputyName { get; set; }
            [TsNull]
            public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey LawOfficerType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
            [TsNull]
            public string PrecinctNumber { get; set; }
            public bool IsServiceOfficer { get; set; }
        }
    }
}