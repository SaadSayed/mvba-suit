using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateSuitCaseTractAngular : RequestHandler<CreateSuitCaseTractAngular.Request, AngularResponseModel<SuitCaseTractModel3>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCaseTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SuitCaseTractModel3> Create(Case @case, Request request)
        {
            var result = _mediator.Send(new CreateSuitCaseTract.Request(@case, request.AccountNumber, request.DeedReference, request.AssessedName, request.LegalDescription, request.MarketValue, request.PropertyType, request.TractDefendants, request.MobileHomeLien, request.NonMvbaClient, request.EnterprisePropertyAccountId, request.SitusAddress)).Result;
            if (result.Item2.HasErrors) // could have warning due to new tract causing addition of a plaintiff, so only check for errors
            {
                return new AngularResponseModel<SuitCaseTractModel3>
                {
                    Alert = result.Item2.ToAlert()
                };
            }

            var tract = _mediator.GetTract(result.Item1);
            var model = _mediator.Send(new ConvertToSuitCaseTractModel3.Request(tract)).Result;
            return new AngularResponseModel<SuitCaseTractModel3>(model, result.Item2.ToAlert());
        }

        protected override AngularResponseModel<SuitCaseTractModel3> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SuitCaseTractModel3>(null, alert);
            }

            var @case = _mediator.GetSuitCase(request.CaseId); // checked

            return Create(@case, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SuitCaseTractModel3>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            [TsNull, CanBeNull]
            public string AccountNumber { get; set; }
            [TsNull, CanBeNull]
            public string DeedReference { get; set; }
            [TsNull, CanBeNull]
            public string AssessedName { get; set; }
            [TsNull, CanBeNull]
            public string LegalDescription { get; set; }
            [TsNull, CanBeNull]
            public AddressRequestModel SitusAddress { get; set; } = new AddressRequestModel();
            public decimal? MarketValue { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(PropertyAccountType))]
            public DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull, CanBeNull]
            public IList<SelectedValueWithIdAndSelected> TractDefendants { get; set; }
            [TsNull, CanBeNull]
            public MobileHomeLienRequestModel MobileHomeLien { get; set; } = new MobileHomeLienRequestModel();
            [TsNull, CanBeNull]
            public NonMvbaClientTractAngularModel NonMvbaClient { get; set; } = new NonMvbaClientTractAngularModel();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; }
        }
    }
}