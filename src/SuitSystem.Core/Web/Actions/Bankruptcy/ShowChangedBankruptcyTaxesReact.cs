using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.NamedConstant;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ShowChangedBankruptcyTaxesReact : RequestHandler<ShowChangedBankruptcyTaxesReact.Request, ReactResponseModel<CaseTaxDisplayReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ShowChangedBankruptcyTaxesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CaseTaxDisplayReactModel> Edit(BankruptcyCase bankruptcyCase)
        {
            bankruptcyCase.TaxesLastChecked = _mediator.CurrentDateTime();
            _mediator.SaveToSqlServer(bankruptcyCase);
            var tractTaxModels = _mediator.Send(new GetCombinedTaxInformationReact.Request(bankruptcyCase)).Result;
            var taxRecordCount = tractTaxModels.SelectMany(x => x.PropertyAccounts).SelectMany(x => x.TaxRecords).Count();
            var displayModels = tractTaxModels.Select(x=>ConvertToTractTaxDisplayReactModel(x, taxRecordCount)).ToList();

            var alert = Alert.Empty();
            var model = new CaseTaxDisplayReactModel
            {
                BankruptcyCaseId = bankruptcyCase.Id.ToString(),
                Tracts = displayModels
            };
            if (displayModels.All(x => !x.CanUpdateTaxes))
            {
                alert = Alert.Success("All taxes are current");
            }

            return new ReactResponseModel<CaseTaxDisplayReactModel>(model, alert);
        }

        private static TractTaxDisplayReactModel ConvertToTractTaxDisplayReactModel(TractTaxReactModel arg, int taxRecordCount)
        {
            var displayModel = new TractTaxDisplayReactModel
            {
                Id = arg.Id.ToString(),
                AccountNumber = arg.AccountNumber,
                Description = arg.Description
            };
            var propertyAccountsWithCanUpdateTaxes = arg.PropertyAccounts.Select(x => ConvertToPropertyAccountTaxDisplayReactModel(x, taxRecordCount)).ToList();
            displayModel.CanUpdateTaxes = propertyAccountsWithCanUpdateTaxes.Any(x => x.Item2);
            displayModel.PropertyAccounts = propertyAccountsWithCanUpdateTaxes.Select(x => x.Item1).ToList();
            return displayModel;
        }

        private static Tuple<PropertyAccountTaxDisplayReactModel, bool> ConvertToPropertyAccountTaxDisplayReactModel(PropertyAccountTaxReactModel propertyAccountTaxModel, int taxRecordCount)
        {
            var displayModel = new PropertyAccountTaxDisplayReactModel
            {
                AccountNumber = propertyAccountTaxModel.AccountNumber,
                DataLoadDate = propertyAccountTaxModel.DataLoadDate,
                EnterpriseAccountNumber = propertyAccountTaxModel.EnterpriseAccountNumber,
                Jurisdiction = propertyAccountTaxModel.Jurisdiction,
                Id = propertyAccountTaxModel.Id,
                Message = propertyAccountTaxModel.Message
            };

            var canUpdateTaxes = false;
            if (!string.IsNullOrEmpty(propertyAccountTaxModel.EnterprisePropertyAccountId))
            {
                canUpdateTaxes = propertyAccountTaxModel.TaxRecords.Any(x => AddUpdatedTaxInformationReact.GetTaxRecordState(x) != TaxUpdateStatus.NoChange);
            }
            else if (string.IsNullOrEmpty(propertyAccountTaxModel.Message.MessageType))
            {
                displayModel.Message = new AlertMessage
                {
                    Message = "Account not Linked to Dataload",
                    MessageType = "warning-1"
                };
            }

            if (canUpdateTaxes)
            {
                displayModel.TaxRecords = propertyAccountTaxModel.TaxRecords
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Where(y =>
                    {
                        var state = AddUpdatedTaxInformationReact.GetTaxRecordState(y);
                        y.TaxRecordState = state.Key;
                        return state != TaxUpdateStatus.NoChange || taxRecordCount <= 100;
                    })
                    .Select(ConvertToTaxRecordTaxDisplayReactModel)
                    .ToList();
            }

            return new Tuple<PropertyAccountTaxDisplayReactModel, bool>(displayModel, canUpdateTaxes);
        }

        private static TaxRecordTaxDisplayReactModel ConvertToTaxRecordTaxDisplayReactModel(TaxRecordTaxReactModel arg)
        {
            return new TaxRecordTaxDisplayReactModel
            {
                BaseTax = arg.BaseTax,
                UpdatedBaseTax = arg.UpdatedBaseTax,
                DelinquencyDate = arg.DelinquencyDate,
                UpdatedDelinquencyDate = arg.UpdatedDelinquencyDate,
                Id = arg.Id,
                Subjurisdiction = arg.Subjurisdiction,
                TaxYear = arg.TaxYear,
                TaxRecordState = arg.TaxRecordState
            };
        }

        protected override ReactResponseModel<CaseTaxDisplayReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CaseTaxDisplayReactModel>
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Edit(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<CaseTaxDisplayReactModel>>
        {
            public Request([NotNull] string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}