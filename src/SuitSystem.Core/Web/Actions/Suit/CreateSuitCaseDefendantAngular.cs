using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateSuitCaseDefendantAngular : RequestHandler<CreateSuitCaseDefendantAngular.Request, AngularResponseModel<DefendantAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCaseDefendantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<DefendantAngularModel> Save(Case @case, IHavePopulateSuitCaseDefendantFields request)
        {
            var defendant = new Defendant();

            var populateAlert = _mediator.Send(new PopulateSuitCaseDefendant.Request(request, defendant, @case)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<DefendantAngularModel>(null, populateAlert);
            }

            var duplicates = @case.Defendants
                .Where(x => (x.Name ?? "").Equals(defendant.Name ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.Alias ?? "").Equals(defendant.Alias ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.Information ?? "").Equals(defendant.Information ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.ServiceAddress?.Street ?? "").Equals(defendant.ServiceAddress?.Street ?? "", StringComparison.CurrentCultureIgnoreCase))
                .Where(x => (x.ServiceAddress?.ZipCode ?? "").Equals(defendant.ServiceAddress?.ZipCode ?? "", StringComparison.CurrentCultureIgnoreCase)) // with street and zip code we could use accumail to get the rest
                .Where(x => x.ServiceAddress?.CountryType == defendant.ServiceAddress?.CountryType)
                .ToList();
            if (duplicates.Any())
            {
                return new AngularResponseModel<DefendantAngularModel>
                {
                    Alert = Alert.Failure("There is already a defendant with the same Name, Alias, Information, and Service Address combination.")
                };
            }

            @case.Defendants.Add(defendant); // updates display order number

            UpdateSuitCaseDefendantAngular.UpdateTracts(request, defendant);

            var notification = _mediator.SaveToSqlServer(defendant);
            foreach (var tract in defendant.GetLinkedTracts())
            {
                _mediator.SaveToSqlServer(tract);
            }

            var alert = notification.BuildAlert<Defendant>(Operation.Save);
            var model = _mediator.Send(new ConvertToSuitCaseDefendantModel.Request(defendant)).Result;
            return new AngularResponseModel<DefendantAngularModel>(model, alert);
        }

        protected override AngularResponseModel<DefendantAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<DefendantAngularModel>(null, alert);
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return Save(@case, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<DefendantAngularModel>>, IHavePopulateSuitCaseDefendantFields
        {
            [TsNull]
            public string Alias { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BusinessIncorporationState { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey BusinessStatus { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Capacity { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey DefendantType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string GivenName { get; set; }
            [TsNull]
            public string Information { get; set; }
            [TsNull]
            public string LienReference { get; set; }
            [TsNull]
            public AddressRequestModel MailingAddress { get; set; } = new AddressRequestModel();
            [TsNull]
            public string MiddleName { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string NameSuffix { get; set; }
            [TsNull]
            public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SecretaryOfStateType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public AddressRequestModel ServiceAddress { get; set; } = new AddressRequestModel();
            [TsNull]
            public string ServiceParty { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServicePartyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServiceType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string SpecialInstructions { get; set; }
            [TsNull]
            public string Surname { get; set; }
            [TsNull]
            public IList<SelectedValueWithIdAndSelected> DefendantTracts { get; set; }
            public bool HasMailingAddress { get; set; }
            [TsNull]
            public string ServiceEmail { get; set; }
        }
    }
}