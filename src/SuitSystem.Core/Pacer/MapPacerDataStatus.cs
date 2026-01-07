using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class MapPacerDataStatus : NotificationHandler<MapPacerDataRequest>
    {
        public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
        {
            var statusLines = group
                .Where(x => x.Contains(':'))
                .Select(x =>
                {
                    var parts = x.Split(':');
                    var type = parts.Reverse().Skip(1).First().Trim();
                    var date = parts.Last().Trim().TryGetDate();

                    return new { Status = type, Date = date };
                })
                .Where(x => x.Date.HasValue)
                .OrderByDescending(x => x.Date)
                .ToList();
            if (!statusLines.Any())
            {
                return;
            }

            foreach (var statusLine in statusLines)
            {
                switch (statusLine.Status)
                {
                    // case "Date dismissed":
                    //     @case.Status = BankruptcyStatusType.Dismissed;
                    //     @case.StatusDate = statusLine.Date;
                    //     return;
                    // case "Date Plan Confirmed":
                    //     @case.Status = BankruptcyStatusType.PlanConfirmed;
                    //     @case.StatusDate = statusLine.Date;
                    //     return;
                    // case "Date terminated":
                    //     @case.Status = BankruptcyStatusType.Discharged;
                    //     @case.StatusDate = statusLine.Date;
                    //     return;
                    case "Date converted":
                        @case.ChapterConversionDate = statusLine.Date;
                        continue; // not a status, so continue
                    case "Date filed":
                        @case.Status = BankruptcyStatusType.Pending;
                        @case.StatusDate = statusLine.Date;
                        return;
                }
            }
        }

        public bool IsMatch(PacerDataGroup group)
        {
            return group.Types.Contains(PacerDataGroupType.Status);
        }

        protected override void Handle(MapPacerDataRequest notification)
        {
            if (!IsMatch(notification.Group))
            {
                return;
            }
            notification.AnyMatched = true;
            Populate(notification.BankruptcyCase, notification.Group, notification.KeepPartialCourt);
        }
    }
}