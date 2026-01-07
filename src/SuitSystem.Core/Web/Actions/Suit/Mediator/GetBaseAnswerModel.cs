using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetBaseAnswerModel : RequestHandler<GetBaseAnswerModel.Request, AnswerModel>
    {
        private readonly IMediator _mediator;

        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBaseAnswerModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private AnswerModel Get(RavenSuitCase suitCase, AnswerType answerType)
        {
            var filingCounty = suitCase.FilingCountyId > 0 ? _mediator.GetCounty(suitCase.FilingCountyId) : new County();

            var answerModel = new AnswerModel
            {
                CaseDetails = suitCase.GetCaseDetails(),
                AnswerType = _mediator.Send(new GetAnswerTypesDropDownList.Request(answerType)).Result,
                CaseId = suitCase.CaseId,
                AnswerDefendants = suitCase
                    .GetActiveDefendants()
                    .Select(x =>
                    {
                        var defendantName = x.Name;
                        if (!(x.ServiceType is null))
                        {
                            defendantName = $"{x.Name} ({x.ServiceType.Description})";
                        }

                        return new KeyValue(x.DefendantId, defendantName);
                    })
                    .ToList(),
                EFilingEnabledForCaseCounty = filingCounty.EFilingLinkEnabled,
                IsDeactivated = suitCase.Inactive
            };
            var validations = _validationService.For<Answer, AnswerModel>().GetValidations(answerModel);
            answerModel.Validation = new ValidationModel(validations);

            answerModel.Attorney = new AttorneyAngularModel
            {
                Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request((Address)null)).Result
            };
            var attorneyValidations = _validationService.For<NonMvbaAttorney, AttorneyAngularModel>().GetValidations(answerModel.Attorney);
            answerModel.Attorney.Validation = new ValidationModel(attorneyValidations);

            return answerModel;
        }

        protected override AnswerModel Handle(Request request)
        {
            return Get(request.SuitCase, request.AnswerType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AnswerModel>
        {
            public Request([NotNull] RavenSuitCase suitCase, AnswerType answerType)
            {
                SuitCase = suitCase;
                AnswerType = answerType;
            }

            public RavenSuitCase SuitCase { get; }
            public AnswerType AnswerType { get; }
        }
    }
}