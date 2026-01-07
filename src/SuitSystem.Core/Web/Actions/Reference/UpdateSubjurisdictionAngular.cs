using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateSubjurisdictionAngular : RequestHandler<UpdateSubjurisdictionAngular.Request, AngularResponseModel<SubjurisdictionModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSubjurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SubjurisdictionModel> Update(Subjurisdiction subjurisdiction, IHavePopulateSubjurisdictionFields request)
        {
            var populateAlert = _mediator.Send(new PopulateSubjurisdiction.Request(request, subjurisdiction)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SubjurisdictionModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(subjurisdiction);
            var alert = notification.BuildAlert<Subjurisdiction>(Operation.Save);
            var model = _mediator.Send(new ConvertToSubjurisdictionModel.Request(subjurisdiction)).Result;
            return new AngularResponseModel<SubjurisdictionModel>(model, alert);
        }

        protected override AngularResponseModel<SubjurisdictionModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<SubjurisdictionModel>(null, alert);
            }
            var (subjurisdiction, subjurisdictionAlert) = _mediator.TryGetSubjurisdictionOrAlert(request.Id);
            if (subjurisdiction is null)
            {
                return new AngularResponseModel<SubjurisdictionModel>(null, subjurisdictionAlert);
            }

            if (!(request.CollectionFees is null))
            {
                foreach (var collectionFee in request.CollectionFees)
                {
                    if (!collectionFee.IsValidRequestComponent(out var componentAlert))
                    {
                        return new AngularResponseModel<SubjurisdictionModel>(null, componentAlert);
                    }
                }
            }

            return Update(subjurisdiction, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SubjurisdictionModel>>, IHavePopulateSubjurisdictionFields
        {
            [TsNotNull]
            public string JurisdictionId { get; set; } = "";
            [TsNotNull]
            public string ContractLongName { get; set; } = "";
            [TsNotNull]
            public string ContractShortName { get; set; } = "";
            [TsNotNull]
            public string ContractSortName { get; set; } = "";
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ContractStatus { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SubjurisdictionType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public string SuitName { get; set; } = "";
            public bool SelfCollect { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId Entity { get; set; }
            public bool IsReport { get; set; }
            public bool IsClient { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PenaltyAndInterestRate { get; set; }
            [TsNull]
            public string AttorneyFeeRate { get; set; }
            [TsNull]
            public string BankruptcyCollectionFeeRate { get; set; }
            public bool IsSelectForProcessing { get; set; }
            [TsNull]
            public string Fee3311Rate { get; set; }
            public bool Fee3311Enabled { get; set; }
            [TsNull]
            public IList<SubjurisdictionCollectionFeeComponentModel> CollectionFees { get; set; }
            [TsNull]
            public string SubjurisdictionDataloadComment { get; set; }
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}