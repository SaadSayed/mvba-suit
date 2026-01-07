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
    public sealed class CreateBankruptcyCaseReact : RequestHandler<CreateBankruptcyCaseReact.Request, ReactResponseModel<BankruptcyCaseReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyCaseReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyCaseReactModel> Save(IHaveCreateBankruptcyCaseFieldsReact request)
        {
            var bankruptcyCase = new BankruptcyCase();
            Notification notification;
            if (!(request.PacerSummary is null) && request.PacerSummary.Trim().Length > 0)
            {
                notification = _mediator.Send(new TryPopulateBankruptcyCaseFromPacerText.Request(request.PacerSummary, bankruptcyCase, true)).Result;
                if (!notification.IsValid)
                {
                    return new ReactResponseModel<BankruptcyCaseReactModel>
                    {
                        Alert = notification.BuildAlert<BankruptcyCase>(Operation.Save)
                    };
                }
                bankruptcyCase.SigningAttorney = _mediator.Send(new TryGetBankruptcySigningAttorney.Request()).Result;
            }

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseReact.Request(request, bankruptcyCase)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyCaseReactModel>(null, populateAlert);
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
                return new ReactResponseModel<BankruptcyCaseReactModel>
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
                return new ReactResponseModel<BankruptcyCaseReactModel>
                {
                    Alert = notification.BuildAlert<BankruptcyCase>(Operation.Save)
                };
            }

            var model = _mediator.Send(new ConvertToBankruptcyCaseReactModel.Request(bankruptcyCase)).Result;
            if (!string.IsNullOrEmpty(request.PacerSummary))
            {
                if (bankruptcyCase.Attorneys.Any(x => x.ParticipantTypeIsUncertain))
                {
                    return new ReactResponseModel<BankruptcyCaseReactModel>(model, Alert.Success("Bankruptcy Case was saved. The system could not be certain about the status of some individuals. Please update them."));
                }
            }

            return new ReactResponseModel<BankruptcyCaseReactModel>(model, Alert.Success("Bankruptcy Case was successfully saved."));
        }

        protected override ReactResponseModel<BankruptcyCaseReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyCaseReactModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyCaseReactModel>>, IHaveCreateBankruptcyCaseFieldsReact
        {
            [TsNull]
            public string CourtStateKey { get; set; }
            [TsNull]
            public string CourtDistrict { get; set; }
            [TsNull]
            public string CourtDivision { get; set; }
            [TsNotNull]
            public string ChapterTypeKey { get; set; } = "";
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