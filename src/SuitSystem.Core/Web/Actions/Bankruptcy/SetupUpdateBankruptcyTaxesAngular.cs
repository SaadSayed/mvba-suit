using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.NamedConstant;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SetupUpdateBankruptcyTaxesAngular : RequestHandler<SetupUpdateBankruptcyTaxesAngular.Request, CasePropertyAccountTaxUpdateAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupUpdateBankruptcyTaxesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CasePropertyAccountTaxUpdateAngularModel Edit(BankruptcyCase bankruptcyCase)
        {
            bankruptcyCase.TaxesLastChecked = _mediator.CurrentDateTime();
            _mediator.SaveToSqlServer(bankruptcyCase);
            var tractTaxModels = _mediator.Send(new GetCombinedTaxInformationAngular.Request(bankruptcyCase)).Result;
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

                    propertyAccountTaxModel.TaxRecords = propertyAccountTaxModel.TaxRecords.Where(y =>
                    {
                        var state = AddUpdatedTaxInformationAngular.GetTaxRecordState(y);
                        y.TaxRecordState = state.Key;
                        return state != TaxUpdateStatus.NoChange || taxRecordCount <= 100;
                    }).OrderBy(x => x.DisplayOrderNumber).ToList();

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
                CaseId = bankruptcyCase.Id.ToString(),
                CaseDetails = bankruptcyCase.GetCaseDetails(),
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
            if (!request.IsValidRequest(out var alert))
            {
                return new CasePropertyAccountTaxUpdateAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Edit(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CasePropertyAccountTaxUpdateAngularModel>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}