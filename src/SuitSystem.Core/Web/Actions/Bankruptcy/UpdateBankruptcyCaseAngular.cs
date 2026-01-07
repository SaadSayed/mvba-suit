using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyCaseAngular : RequestHandler<UpdateBankruptcyCaseAngular.Request, AngularResponseModel<BankruptcyCaseViewModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyCaseViewModel> Update(BankruptcyCase bankruptcyCase, IHaveUpdateBankruptcyCaseFieldsAngular request)
        {
            bankruptcyCase.AssetType = AssetType.GetFor(request.Asset?.SelectedValue?.Key).OrDefault();
            var chapterConversionDate = request.ChapterConversionDate.TryGetDate();
            bankruptcyCase.ChapterConversionDate = chapterConversionDate;

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseAngular.Request(request, bankruptcyCase)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyCaseViewModel>(null, populateAlert);
            }

            bankruptcyCase.StatusDate = request.StatusDate.TryGetDate();

            bankruptcyCase.CaseAlert = request.CaseAlert;

            if (!(request.Status?.SelectedValue?.Key is null) && !string.IsNullOrEmpty(request.Status.SelectedValue.Key))
            {
                var status = BankruptcyStatusType.GetFor(request.Status.SelectedValue.Key); // checked
                bankruptcyCase.Status = status;
            }

            if (!(request.SigningAttorney?.SelectedValue is null))
            {
                var attorney = _mediator.GetAttorney(request.SigningAttorney.SelectedValue.Id); // checked
                bankruptcyCase.SigningAttorney = attorney;
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            foreach (var historyItem in bankruptcyCase.BankruptcyCaseHistory.Where(x => x.Id == 0))
            {
                _mediator.SaveToSqlServer(historyItem);
            }

            var alert = notification.ToAlert("Bankruptcy Case was successfully updated.");
            var model = _mediator.Send(new ConvertToBankruptcyCaseViewModel.Request(bankruptcyCase)).Result;
            return new AngularResponseModel<BankruptcyCaseViewModel>(model, alert);
        }

        protected override AngularResponseModel<BankruptcyCaseViewModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyCaseViewModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            return Update(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyCaseViewModel>>, IHaveUpdateBankruptcyCaseFieldsAngular
        {
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtState { get; set; } = new SemanticDropDownListModel();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtDistrict { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtDivision { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Asset { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ChapterType { get; set; } = new SemanticDropDownListModel();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Status { get; set; } = new SemanticDropDownListModel();
            [TsNull, ValidationMapsToDomainObjectField(nameof(SigningAttorney), true), ValidationIsNotPrimaryKeyForThisRequest]
            public DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull]
            public string CaseNumber { get; set; } = "";
            [TsNull]
            public string ChapterConversionDate { get; set; }
            [TsNotNull]
            public string DateFiled { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            [TsNull]
            public string StatusDate { get; set; }
            [TsNull]
            public string CaseAlert { get; set; }
            [TsNull]
            public string Judge { get; set; }
        }
    }
}