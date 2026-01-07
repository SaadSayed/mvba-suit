using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateSuitCaseAngular : RequestHandler<CreateSuitCaseAngular.Request, AngularResponseModel<SuitCaseEditModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SuitCaseEditModel> Save(IHavePopulateSuitCaseFields request)
        {
            var @case = new Case();

            var populateAlert = _mediator.Send(new PopulateSuitCase.Request(request, @case)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SuitCaseEditModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(@case);
            var model = _mediator.Send(new ConvertToSuitCaseEditModel.Request(@case)).Result;

            var alert = notification.BuildAlert<Case>(Operation.Save);
            return new AngularResponseModel<SuitCaseEditModel>(model, alert);
        }

        protected override AngularResponseModel<SuitCaseEditModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SuitCaseEditModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SuitCaseEditModel>>, IHavePopulateSuitCaseFields
        {
            [TsNull]
            public string CauseNumber { get; set; }
            [TsNull]
            public string PlaintiffStyling { get; set; }
            [TsNull]
            public string DefendantStyling { get; set; }
            [TsNull]
            public string FileDate { get; set; }
            [TsNull]
            public string LatestPetitionAmendFileDate { get; set; }
            [TsNull]
            public string LatestInterventionAmendFileDate { get; set; }
            [TsNull]
            public string JudgmentDate { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId County { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtType { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey LegalAssistant { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey JudgmentType { get; set; }
            public bool ShouldBeDeleted { get; set; }
            [TsNull]
            public string CaseAlert { get; set; }
            [TsNotNull]
            public RadioButtonListRequestModelHavingSelectedKey SuitType { get; set; } = new RadioButtonListRequestModelHavingSelectedKey();
        }
    }
}