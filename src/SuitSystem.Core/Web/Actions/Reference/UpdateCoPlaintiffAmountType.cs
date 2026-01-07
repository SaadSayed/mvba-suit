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
    public sealed class UpdateCoPlaintiffAmountType : RequestHandler<UpdateCoPlaintiffAmountType.Request, ReactResponseModel<CoPlaintiffAmountTypeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCoPlaintiffAmountType(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CoPlaintiffAmountTypeModel> Update(CommonCoPlaintiffAmountType commonCoPlaintiffAmountType, IHavePopulateCoPlaintiffAmountTypeFields request)
        {
            var populateAlert = _mediator.Send(new PopulateCommonCoPlaintiffAmountType.Request(request, commonCoPlaintiffAmountType)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CoPlaintiffAmountTypeModel>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(commonCoPlaintiffAmountType);
            alert = alert.ToAlert("Amount Type successfully updated.");
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<CoPlaintiffAmountTypeModel>(null, alert);
            }

            var converted = _mediator.Send(new ConvertToCommonCoPlaintiffAmountTypeModel.Request(commonCoPlaintiffAmountType)).Result;
            return new ReactResponseModel<CoPlaintiffAmountTypeModel>(converted, alert);
        }

        protected override ReactResponseModel<CoPlaintiffAmountTypeModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CoPlaintiffAmountTypeModel>(null, alert);
            }

            var commonCoPlaintiffAmountType = _mediator.GetCommonCoPlaintiffAmountType(request.Id); // checked

            return Update(commonCoPlaintiffAmountType, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CoPlaintiffAmountTypeModel>>, IHavePopulateCoPlaintiffAmountTypeFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonCoPlaintiffAmountType))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Description { get; set; } = "";
            public bool Inactive { get; set; }
            [TsNotNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
            public string Fee { get; set; } = "";
        }
    }
}