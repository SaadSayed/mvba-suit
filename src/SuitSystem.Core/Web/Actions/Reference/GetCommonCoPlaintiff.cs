using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetCommonCoPlaintiff : RequestHandler<GetCommonCoPlaintiff.Request, ReactResponseModel<CommonCoPlaintiffModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonCoPlaintiff(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonCoPlaintiffModel> Edit(CommonCoPlaintiff commonCoPlaintiff)
        {
            var coPlaintiffModel = _mediator.Send(new ConvertToCommonCoPlaintiffModel.Request(commonCoPlaintiff)).Result;
            return new ReactResponseModel<CommonCoPlaintiffModel>(coPlaintiffModel, Alert.Empty());
        }

        protected override ReactResponseModel<CommonCoPlaintiffModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonCoPlaintiffModel>(null, alert);
            }

            var commonCoPlaintiff = _mediator.GetCommonCoPlaintiff(request.CommonCoPlaintiffId); // checked

            return Edit(commonCoPlaintiff);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonCoPlaintiffModel>>
        {
            public Request([NotNull] string commonCoPlaintiffId)
            {
                CommonCoPlaintiffId = commonCoPlaintiffId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonCoPlaintiff))]
            public string CommonCoPlaintiffId { get; }
        }
    }
}