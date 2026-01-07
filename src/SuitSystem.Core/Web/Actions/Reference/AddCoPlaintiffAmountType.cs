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
    public sealed class AddCoPlaintiffAmountType : RequestHandler<AddCoPlaintiffAmountType.Request, ReactResponseModel<CoPlaintiffAmountTypeModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddCoPlaintiffAmountType(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CoPlaintiffAmountTypeModel> Add(CommonCoPlaintiff coPlaintiff, IHavePopulateCoPlaintiffAmountTypeFields request)
        {
            var commonCoPlaintiffAmountType = new CommonCoPlaintiffAmountType();

            var populateAlert = _mediator.Send(new PopulateCommonCoPlaintiffAmountType.Request(request, commonCoPlaintiffAmountType)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CoPlaintiffAmountTypeModel>(null, populateAlert);
            }

            coPlaintiff.AmountTypes.Add(commonCoPlaintiffAmountType);
            var alert = _mediator.SaveToSqlServer(commonCoPlaintiffAmountType);
            alert = alert.ToAlert("Amount Type successfully saved.");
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

            var commonCoPlaintiff = _mediator.GetCommonCoPlaintiff(request.CoPlaintiffId); // checked

            return Add(commonCoPlaintiff, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CoPlaintiffAmountTypeModel>>, IHavePopulateCoPlaintiffAmountTypeFields
        {
            [TsNotNull]
            public string Description { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(CommonCoPlaintiff))]
            public string CoPlaintiffId { get; set; } = "";
            public bool Inactive { get; set; }
            [TsNotNull]
            public string Fee { get; set; } = "";
        }
    }

    public interface IHavePopulateCoPlaintiffAmountTypeFields : IAmValidatable
    {
        [TsNotNull, NotNull, ValidationRequireNonEmpty]
        string Description { get; set; }
        bool Inactive { get; set; }
        [TsNotNull, NotNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        string Fee { get; set; }
    }
}