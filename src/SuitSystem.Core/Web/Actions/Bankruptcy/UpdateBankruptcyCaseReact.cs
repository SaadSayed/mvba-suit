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
    public sealed class UpdateBankruptcyCaseReact : RequestHandler<UpdateBankruptcyCaseReact.Request, ReactResponseModel<BankruptcyCaseReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyCaseReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyCaseReactModel> Update(BankruptcyCase bankruptcyCase, IHaveUpdateBankruptcyCaseFieldsReact request)
        {
            bankruptcyCase.AssetType = AssetType.GetFor(request.AssetTypeKey).OrDefault();
            var chapterConversionDate = request.ChapterConversionDate.TryGetDate();
            bankruptcyCase.ChapterConversionDate = chapterConversionDate;

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseReact.Request(request, bankruptcyCase)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyCaseReactModel>(null, populateAlert);
            }

            bankruptcyCase.StatusDate = request.StatusDate.TryGetDate();

            bankruptcyCase.CaseAlert = request.CaseAlert;

            if (!string.IsNullOrEmpty(request.StatusKey))
            {
                var status = BankruptcyStatusType.GetFor(request.StatusKey); // checked
                bankruptcyCase.Status = status;
            }

            if (!(request.SigningAttorneyKey is null))
            {
                var attorney = _mediator.GetAttorney(request.SigningAttorneyKey); // checked
                bankruptcyCase.SigningAttorney = attorney;
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            foreach (var historyItem in bankruptcyCase.BankruptcyCaseHistory.Where(x => x.Id == 0))
            {
                _mediator.SaveToSqlServer(historyItem);
            }

            var alert = notification.ToAlert("Bankruptcy Case was successfully updated.");
            var model = _mediator.Send(new ConvertToBankruptcyCaseReactModel.Request(bankruptcyCase)).Result;
            return new ReactResponseModel<BankruptcyCaseReactModel>(model, alert);
        }

        protected override ReactResponseModel<BankruptcyCaseReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyCaseReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            return Update(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyCaseReactModel>>, IHaveUpdateBankruptcyCaseFieldsReact
        {
            [TsNull]
            public string CourtStateKey { get; set; }
            [TsNull]
            public string CourtDistrict { get; set; }
            [TsNull]
            public string CourtDivision { get; set; }
            [TsNotNull]
            public string AssetTypeKey { get; set; } = "";
            [TsNotNull]
            public string ChapterTypeKey { get; set; } = "";
            [TsNull]
            public string StatusKey { get; set; }
            [TsNull]
            public string SigningAttorneyKey { get; set; }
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