using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

using SubjurisdictionModel = SuitSystem.Core.Web.Models.JSON.SubjurisdictionModel;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class AddSubjurisdictionCollectionFeeAngular : RequestHandler<AddSubjurisdictionCollectionFeeAngular.Request, SubjurisdictionModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSubjurisdictionCollectionFeeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SubjurisdictionModel Add(Request request)
        {

            var (subjurisdiction, subjurisdictionAlert) = _mediator.TryGetSubjurisdictionOrAlert(request.Id);
            if (subjurisdiction is null)
            {
                return new SubjurisdictionModel
                {
                    Alert = subjurisdictionAlert
                };
            }

            var (effectiveYear, effectiveYearAlert) = request.AddCollectionFeeEffectiveYear.TryGetYearOrAlert("effective year");
            if (effectiveYear is null)
            {
                return new SubjurisdictionModel
                {
                    Alert = effectiveYearAlert
                };
            }

            if (request.AddCollectionFeeRate is null)
            {
                return new SubjurisdictionModel
                {
                    Alert = Alert.Failure("Rate cannot be empty.")
                };
            }

            if (request.AddCollectionFeeRate < 0)
            {
                return new SubjurisdictionModel
                {
                    Alert = Alert.Failure("Rate cannot be negative.")
                };
            }

            if (request.AddCollectionFeeRate > 1)
            {
                return new SubjurisdictionModel
                {
                    Alert = Alert.Failure("Rate cannot be greater than 1.")
                };
            }
            var collectionFee = new SubjurisdictionCollectionFee
            {
                EffectiveYear = effectiveYear.Value,
                CollectionFeeRate = request.AddCollectionFeeRate.Value
            };
            subjurisdiction.SubjurisdictionCollectionFees.Add(collectionFee);
            var notification = _mediator.SaveToSqlServer(collectionFee);

            var result = _mediator.Send(new ConvertToSubjurisdictionModel.Request(subjurisdiction)).Result;
            result.Alert = notification.ToAlert("Collection Fee successfully saved.");
            return result;
        }

        protected override SubjurisdictionModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SubjurisdictionModel
                {
                    Alert = alert
                };
            }
            return Add(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubjurisdictionModel>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string AddCollectionFeeEffectiveYear { get; set; } = "";
            public decimal? AddCollectionFeeRate { get; set; }
        }
    }
}