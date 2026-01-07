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
    public sealed class CreateSuitCaseTractCoPlaintiffAngular : RequestHandler<CreateSuitCaseTractCoPlaintiffAngular.Request, AngularResponseModel<TractCoPlaintiffModel2>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitCaseTractCoPlaintiffAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<TractCoPlaintiffModel2> Update(Tract tract, IHavePopulateTractCoPlaintiffFields request)
        {
            var tractCoPlaintiff = new TractCoPlaintiff();

            var populateAlert = _mediator.Send(new PopulateSuitCaseTractCoPlaintiff.Request(request, tractCoPlaintiff)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<TractCoPlaintiffModel2>(null, populateAlert);
            }

            tractCoPlaintiff.Tract = tract;
            tract.TractCoPlaintiffs.Add(tractCoPlaintiff);

            var notification = _mediator.SaveToSqlServer(tractCoPlaintiff);
            var model = _mediator.Send(new ConvertToSuitCaseTractCoPlaintiffModel.Request(tractCoPlaintiff)).Result;
            return new AngularResponseModel<TractCoPlaintiffModel2>(model, notification.BuildAlert<TractCoPlaintiff>(Operation.Save));
        }

        protected override AngularResponseModel<TractCoPlaintiffModel2> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<TractCoPlaintiffModel2>(null, alert);
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return Update(tract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<TractCoPlaintiffModel2>>, IHavePopulateTractCoPlaintiffFields
        {
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId CommonCoPlaintiff { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; set; } = "";
        }
    }
}