using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyCaseAngular : RequestHandler<CreateBankruptcyCaseAngular.Request, AngularResponseModel<BankruptcyCaseViewModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyCaseAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyCaseViewModel> Save(IHaveCreateBankruptcyCaseFieldsAngular request)
        {
            var bankruptcyCase = new BankruptcyCase();
            Notification notification;
            if (!(request.PacerSummary is null) && request.PacerSummary.Trim().Length > 0)
            {
                notification = _mediator.Send(new TryPopulateBankruptcyCaseFromPacerText.Request(request.PacerSummary, bankruptcyCase, true)).Result;
                if (!notification.IsValid)
                {
                    return new AngularResponseModel<BankruptcyCaseViewModel>
                    {
                        Alert = notification.BuildAlert<BankruptcyCase>(Operation.Save)
                    };
                }
                bankruptcyCase.SigningAttorney = _mediator.Send(new TryGetBankruptcySigningAttorney.Request()).Result;
            }

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseAngular.Request(request, bankruptcyCase)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyCaseViewModel>(null, populateAlert);
            }

            // these fields are not visible in the UI
            if (bankruptcyCase.AssetType is null)
            {
                bankruptcyCase.AssetType = AssetType.GetDefault();
            }

            if (bankruptcyCase.Status is null)
            {
                bankruptcyCase.Status = BankruptcyStatusType.GetDefault();
                bankruptcyCase.StatusDate = bankruptcyCase.DateFiled;
            }

            notification = _mediator.SaveToSqlServer(bankruptcyCase).ToNotification();
            if (!notification.IsValid)
            {
                return new AngularResponseModel<BankruptcyCaseViewModel>
                {
                    Alert = notification.BuildAlert<BankruptcyCase>(Operation.Save)
                };
            }

            foreach (var participant in bankruptcyCase.Participants)
            {
                notification.Add(_mediator.SaveToSqlServer(participant).ToNotification());
                foreach (var alternateName in participant.OtherNames)
                {
                    notification.Add(_mediator.SaveToSqlServer(alternateName).ToNotification());
                }
            }

            foreach (var otherName in bankruptcyCase.OtherBusinessNames)
            {
                notification.Add(_mediator.SaveToSqlServer(otherName).ToNotification());
            }

            foreach (var bankruptcyAttorney in bankruptcyCase.Attorneys)
            {
                notification.Add(_mediator.SaveToSqlServer(bankruptcyAttorney).ToNotification());
            }

            if (!notification.IsValid)
            {
                return new AngularResponseModel<BankruptcyCaseViewModel>
                {
                    Alert = notification.BuildAlert<BankruptcyCase>(Operation.Save)
                };
            }

            var model = _mediator.Send(new ConvertToBankruptcyCaseViewModel.Request(bankruptcyCase)).Result;
            if (!string.IsNullOrEmpty(request.PacerSummary))
            {
                if (bankruptcyCase.Attorneys.Any(x => x.ParticipantTypeIsUncertain))
                {
                    return new AngularResponseModel<BankruptcyCaseViewModel>(model, Alert.Success("Bankruptcy Case was saved. The system could not be certain about the status of some individuals. Please update them."));
                }
            }

            return new AngularResponseModel<BankruptcyCaseViewModel>(model, Alert.Success("Bankruptcy Case was successfully saved."));
        }

        protected override AngularResponseModel<BankruptcyCaseViewModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyCaseViewModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyCaseViewModel>>, IHaveCreateBankruptcyCaseFieldsAngular
        {
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtState { get; set; } = new SemanticDropDownListModel();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtDistrict { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey CourtDivision { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ChapterType { get; set; } = new SemanticDropDownListModel();
            [TsNotNull]
            public string CaseNumber { get; set; } = "";
            [TsNotNull]
            public string DateFiled { get; set; } = "";
            [TsNull]
            public string PacerSummary { get; set; }
            [TsNull]
            public string Judge { get; set; }
        }
    }
}