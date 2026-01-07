using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.NamedConstant;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseCurrentTaxes : RequestHandler<GetSuitCaseCurrentTaxes.Request, CasePropertyAccountTaxUpdateAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseCurrentTaxes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CasePropertyAccountTaxUpdateAngularModel Edit(Case @case)
        {
            @case.TaxesLastChecked = _mediator.CurrentDateTime();
            _mediator.SaveToSqlServer(@case);
            var tractTaxModels = _mediator.Send(new GetCombinedTaxInformationAngular.Request(@case)).Result;
            var taxRecordCount = tractTaxModels.SelectMany(x => x.PropertyAccounts).SelectMany(x => x.TaxRecords).Count();
            foreach (var tractTaxModel in tractTaxModels)
            {
                foreach (var propertyAccountTaxModel in tractTaxModel.PropertyAccounts)
                {
                    if (!(propertyAccountTaxModel.EnterprisePropertyAccountId is null))
                    {
                        propertyAccountTaxModel.CanUpdateTaxes = propertyAccountTaxModel.TaxRecords.Any(x => AddUpdatedTaxInformationAngular.GetTaxRecordState(x) != TaxUpdateStatus.NoChange);
                    }
                    else if (propertyAccountTaxModel.Message.MessageType is null)
                    {
                        propertyAccountTaxModel.Message = new AlertMessage
                        {
                            Message = "Account not Linked to Dataload",
                            MessageType = "warning-1"
                        };
                    }

                    propertyAccountTaxModel.TaxRecords = propertyAccountTaxModel.TaxRecords
                        .Where(y =>
                        {
                            var state = AddUpdatedTaxInformationAngular.GetTaxRecordState(y);
                            y.TaxRecordState = state.Key;
                            return state != TaxUpdateStatus.NoChange || taxRecordCount <= 100;
                        })
                        .OrderBy(x => x.DisplayOrderNumber)
                        .ToList();

                    foreach (var taxRecordTaxModel in propertyAccountTaxModel.TaxRecords)
                    {
                        taxRecordTaxModel.DisplayBaseTax = taxRecordTaxModel.BaseTax.FormatAsTwoDigitDecimalValue();
                        taxRecordTaxModel.DisplayUpdatedBaseTax = taxRecordTaxModel.UpdatedBaseTax.FormatAsTwoDigitDecimalValue();
                        taxRecordTaxModel.DisplayDelinquencyDate = taxRecordTaxModel.DelinquencyDate.DisplayAs_9_23_1976();
                        taxRecordTaxModel.DisplayUpdatedDelinquencyDate = taxRecordTaxModel.UpdatedDelinquencyDate.DisplayAs_9_23_1976();
                    }
                }

                tractTaxModel.CanUpdateTaxes = tractTaxModel.PropertyAccounts.Any(x => x.CanUpdateTaxes);
            }

            var model = new CasePropertyAccountTaxUpdateAngularModel
            {
                CaseId = @case.Id.ToString(),
                CaseDetails = @case.GetCaseDetails(),
                CanUpdateTaxes = tractTaxModels.Any(x => x.CanUpdateTaxes),
                Tracts = tractTaxModels,
                TaxRecordCount = taxRecordCount
            };
            if (tractTaxModels.All(x => !x.CanUpdateTaxes))
            {
                model.Alert = Alert.Success("All taxes are current");
            }

            return model;
        }

        protected override CasePropertyAccountTaxUpdateAngularModel Handle(Request request)
        {
            return Edit(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CasePropertyAccountTaxUpdateAngularModel>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}