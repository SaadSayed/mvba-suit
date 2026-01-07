using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetSuitLastActionsForSaleEvent : RequestHandler<GetSuitLastActionsForSaleEvent.Request, List<SuitLastAction>>
    {
        public static List<SuitLastAction> Get(SaleEvent saleEvent)
        {
            var tract = saleEvent.Tract;
            // ReSharper disable once PossibleNullReferenceException
            if (!tract.Inactive) // tract has to be set for last action to fire
            {
                return TractPropertyAccountFilter.Active.GetFrom(tract)
                    .Where(x => !(x.EnterprisePropertyAccountId is null))
                    .Select(source =>
                    {
                        if (!(source.EnterprisePropertyAccountId is null))
                        {
                            return new SuitLastAction
                            {
                                CaseCauseNumberForChangeDetection = source.Tract.Case.CauseNumber,
                                CauseNumber = source.GetLastActionCauseNumber(),
                                JudgmentDate = source.GetLastActionJudgmentDate(),
                                JudgmentFromYear = source.JudgmentFromYear(),
                                JudgmentToYear = source.JudgmentToYear(),
                                EnterprisePropertyAccountId = source.EnterprisePropertyAccountId,
                                SendLastAction = true,
                                PropertyAccountHistory = new PropertyAccountHistory
                                {
                                    CreateDate = saleEvent.CreateDate,
                                    EventDate = saleEvent.EventDate,
                                    TypeCode = GetSuitLastActionForTractPropertyAccountEvent.TypeCode,
                                    Description = saleEvent.LastActionMessage,
                                    User = saleEvent.CreatedBy.Key
                                }
                            };
                        }

                        return new SuitLastAction();
                    })
                    .ToList();
            }

            return new List<SuitLastAction>();
        }

        protected override List<SuitLastAction> Handle(Request request)
        {
            return Get(request.SaleEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<SuitLastAction>>
        {
            public Request(SaleEvent saleEvent)
            {
                SaleEvent = saleEvent;
            }

            public SaleEvent SaleEvent { get; }
        }
    }
}