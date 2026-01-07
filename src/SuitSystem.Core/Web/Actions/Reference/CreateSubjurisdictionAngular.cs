using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateSubjurisdictionAngular : RequestHandler<CreateSubjurisdictionAngular.Request, AngularResponseModel<SubjurisdictionModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSubjurisdictionAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<SubjurisdictionModel> Save(IHaveCreateSubjurisdictionFields request)
        {
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionId); // checked
            var notification = new Notification();
            if (jurisdiction.Subjurisdictions.Any(x => x.SubjurisdictionCode == request.SubjurisdictionCode))
            {
                notification.Add(Notification.ErrorFor("A Subjurisdiction with code " + request.SubjurisdictionCode + " already exists."));
                return new AngularResponseModel<SubjurisdictionModel>(null, notification.BuildAlert<Subjurisdiction>(Operation.Save));
            }

            var subjurisdiction = new Subjurisdiction
            {
                Jurisdiction = jurisdiction
            };

            var populateAlert = _mediator.Send(new PopulateSubjurisdiction.Request(request, subjurisdiction)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<SubjurisdictionModel>(null, populateAlert);
            }

            subjurisdiction.SubjurisdictionCode = request.SubjurisdictionCode;
            // ReSharper disable once AssignNullToNotNullAttribute
            _ = subjurisdiction.Key = null; // force the Key to rebuild
            subjurisdiction.Active = true;
            jurisdiction.Subjurisdictions.Add(subjurisdiction);

            var index = 1;
            foreach (var subj in jurisdiction.Subjurisdictions.OrderBy(x => x.DisplayOrderNumber).ThenBy(x => x.Id != subjurisdiction.Id))
            {
                subj.DisplayOrderNumber = index++;
                _mediator.SaveToSqlServer(subj);
            }

            var saveAlert = _mediator.SaveToSqlServer(subjurisdiction);
            notification.Add(saveAlert.ToNotification());
            _mediator.SaveToSqlServer(subjurisdiction.Jurisdiction);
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
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<SubjurisdictionModel>>, IHaveCreateSubjurisdictionFields
        {
            [TsNotNull]
            public string ContractSortName { get; set; } = "";
            [TsNotNull]
            public string SubjurisdictionCode { get; set; } = "";
            public bool IsSelectForProcessing { get; set; }
            [TsNotNull]
            public string ContractLongName { get; set; } = "";
            [TsNotNull]
            public string ContractShortName { get; set; } = "";
            public bool IsClient { get; set; }
            [TsNotNull]
            public string SuitName { get; set; } = "";
            public bool SelfCollect { get; set; }
            [TsNotNull]
            public string JurisdictionId { get; set; } = "";
            [TsNull]
            public string AttorneyFeeRate { get; set; }
            public bool IsReport { get; set; }
            [TsNull]
            public string Fee3311Rate { get; set; }
            public bool Fee3311Enabled { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PenaltyAndInterestRate { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId Entity { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ContractStatus { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public IList<SubjurisdictionCollectionFeeComponentModel> CollectionFees { get; set; }
            [TsNull]
            public string SubjurisdictionDataloadComment { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SubjurisdictionType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string BankruptcyCollectionFeeRate { get; set; }
        }
    }
}