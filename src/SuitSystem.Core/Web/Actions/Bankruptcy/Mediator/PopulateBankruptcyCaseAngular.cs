using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyCaseAngular : RequestHandler<PopulateBankruptcyCaseAngular.Request, Alert>
    {
        private readonly DateTime _currentDateTime;
        private readonly User _currentUser;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyCaseAngular(
            ISystemService systemService,
            IMediator mediator)
        {
            _mediator = mediator;
            _currentDateTime = systemService.CurrentDateTime;
            _currentUser = mediator.CurrentUser();
        }

        public static string FormatBankruptcyCaseNumber(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            var digits = new string(value.Where(char.IsDigit).ToArray());
            return digits.Substring(0, 2) + "-" + digits.Substring(2);
        }
        
        private Alert Populate(IHavePopulateBankruptcyCaseFieldsAngular source, BankruptcyCase bankruptcyCase)
        {
            if (!source.IsValid<BankruptcyCase>(out var alert))
            {
                return alert;
            }

            bankruptcyCase.CaseNumber = FormatBankruptcyCaseNumber(source.CaseNumber);
            var courtDivision = _mediator.Send(new ConvertNullBankruptcyCourtDropDownListValueToNull.Request(source.CourtDivision?.SelectedValue?.Key)).Result;
            var courtDistrict = _mediator.Send(new ConvertNullBankruptcyCourtDropDownListValueToNull.Request(source.CourtDistrict?.SelectedValue?.Key)).Result;
            bankruptcyCase.Court = _mediator.Send(new GetBankruptcyCourtByStateDistrictAndDivision.Request(State.GetFor(source.CourtState?.SelectedValue?.Key), courtDistrict, courtDivision)).Result;
            if (bankruptcyCase.Court is null)
            {
                return Alert.Failure("Unable to find a matching court.");
            }
            bankruptcyCase.DateFiled = source.DateFiled.GetDate();
            bankruptcyCase.Judge = source.Judge;

            var oldChapterType = bankruptcyCase.ChapterType;
            bankruptcyCase.ChapterType = ChapterType.GetFor(source.ChapterType.SelectedValue?.Key);

            if (bankruptcyCase.Id > 0 && !(bankruptcyCase.ChapterType is null) && oldChapterType != bankruptcyCase.ChapterType)
            {
                var currentDateTime = _currentDateTime;
                var @event = new BankruptcyCaseEvent
                {
                    BankruptcyCase = bankruptcyCase,
                    CreateDate = currentDateTime,
                    CreatedBy = _currentUser,
                    Event = BankruptcyCaseEventType.ChapterChanged,
                    EventDate = bankruptcyCase.ChapterConversionDate,
                    Details = "Case Converted to " + bankruptcyCase.ChapterType.Description
                };
                bankruptcyCase.BankruptcyCaseHistory.Add(@event);
            }

            if (bankruptcyCase.Id == 0)
            {
                bankruptcyCase.SigningAttorney = _mediator.Send(new TryGetBankruptcySigningAttorney.Request()).Result;
                bankruptcyCase.CreateDate = _currentDateTime;
                bankruptcyCase.CreatedBy = _currentUser;
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateBankruptcyCaseFieldsAngular source, BankruptcyCase bankruptcyCase)
            {
                Source = source;
                BankruptcyCase = bankruptcyCase;
            }

            public IHavePopulateBankruptcyCaseFieldsAngular Source { get; }
            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}