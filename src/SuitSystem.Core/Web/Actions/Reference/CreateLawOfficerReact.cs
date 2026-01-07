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
    public sealed class CreateLawOfficerReact : RequestHandler<CreateLawOfficerReact.Request, ReactResponseModel<LawOfficerReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateLawOfficerReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<LawOfficerReactModel> Save(IHaveCreateLawOfficerFieldsReact request)
        {
            var lawOfficer = new LawOfficer();

            var populateAlert = _mediator.Send(new PopulateLawOfficerReact.Request(lawOfficer, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<LawOfficerReactModel>(null, populateAlert);
            }

            var lawOfficerType = LawOfficerType.GetFor(request.LawOfficerTypeKey);
            var county = _mediator.GetCounty(request.CountyKey); // checked
            lawOfficer.County = county;

            int? precinctNumber = null;
            if (!string.IsNullOrEmpty(request.PrecinctNumber))
            {
                if (!int.TryParse(request.PrecinctNumber, out var pn))
                {
                    return new ReactResponseModel<LawOfficerReactModel>(null, Alert.Failure("'" + request.PrecinctNumber + "' is not a valid precinct number."));
                }

                precinctNumber = pn;
            }

            var existing = _mediator.Send(new GetLawOfficerByCountyOfficerTypeAndPrecinctNumber.Request(lawOfficer.County, lawOfficerType, precinctNumber)).Result;
            if (!(existing is null) && existing.Id != lawOfficer.Id)
            {
                return new ReactResponseModel<LawOfficerReactModel>(null, Alert.Failure("There is already a " + lawOfficerType + " in " + lawOfficer.County.Name + (precinctNumber is null ? "" : " precinct " + precinctNumber)));
            }

            lawOfficer.PrecinctNumber = precinctNumber;
            lawOfficer.LawOfficerType = lawOfficerType;

            var notification = _mediator.SaveToSqlServer(lawOfficer);
            var result = new ReactResponseModel<LawOfficerReactModel>
            {
                Alert = notification.BuildAlert<LawOfficer>(Operation.Save),
                Item = _mediator.Send(new ConvertToLawOfficerReactModel.Request(lawOfficer)).Result
            };
            return result;
        }

        protected override ReactResponseModel<LawOfficerReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LawOfficerReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LawOfficerReactModel>>, IHaveCreateLawOfficerFieldsReact
        {
            public RequestUsAddressModel Address { get; set; } = new RequestUsAddressModel();
            [TsNull]
            public string Comment { get; set; }
            [TsNull]
            public string ContactName { get; set; }
            [TsNotNull]
            public string CountyKey { get; set; } = "";
            [TsNull]
            public string DeputyName { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; } = new RequestPhoneModel();
            [TsNotNull]
            public string LawOfficerTypeKey { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public RequestPhoneModel Phone { get; set; } = new RequestPhoneModel();
            [TsNull]
            public string PrecinctNumber { get; set; }
            public bool IsServiceOfficer { get; set; }
        }
    }
}