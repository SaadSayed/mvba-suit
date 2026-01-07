using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.LastActions
{
	[UsedImplicitly]
	public sealed class UpdateSuitLastActionAsync : RequestHandler<UpdateSuitLastActionAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateSuitLastActionAsync(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Notification<ResultType> UpdateEnterprisePropertyAccountWithSuitInfo(SuitLastAction lastAction)
		{
			var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(lastAction.EnterprisePropertyAccountId);
			var oneOffPropertyAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(lastAction.EnterprisePropertyAccountId)).Result;

			try
			{
				if (!(enterprisePropertyAccount is null))
				{
                    if (string.IsNullOrEmpty(enterprisePropertyAccount.GetSuitCauseNumber()) || 
                        enterprisePropertyAccount.GetSuitCauseNumber() != lastAction.CauseNumber ||
                        enterprisePropertyAccount.GetJudgmentDate() != lastAction.JudgmentDate)
                    {
                        enterprisePropertyAccount.SetSuitCauseNumber(lastAction.CauseNumber, InformationSource.MvbaKey);
                        enterprisePropertyAccount.SetJudgmentDate(lastAction.JudgmentDate, InformationSource.MvbaKey);
                    }

                    enterprisePropertyAccount.History.Add(lastAction.PropertyAccountHistory);
					_mediator.Send(new UpdateEnterprisePropertyAccount.Request(enterprisePropertyAccount)).Wait();
				}
				if (!(oneOffPropertyAccount is null))
				{
                    if (string.IsNullOrEmpty(oneOffPropertyAccount.GetSuitCauseNumber()) || 
                        oneOffPropertyAccount.GetSuitCauseNumber() != lastAction.CauseNumber ||
                        oneOffPropertyAccount.GetJudgmentDate() != lastAction.JudgmentDate)
                    {
                        oneOffPropertyAccount.SetSuitCauseNumber(lastAction.CauseNumber, InformationSource.MvbaKey);
                        oneOffPropertyAccount.SetJudgmentDate(lastAction.JudgmentDate, InformationSource.MvbaKey);
                    }

                    oneOffPropertyAccount.History.Add(lastAction.PropertyAccountHistory);
					_mediator.Send(new UpdateOneOffEnterprisePropertyAccount.Request(oneOffPropertyAccount)).Wait();
				}

				return new Notification<ResultType>
				{
					Item = ResultType.Processed
				};
			}
			catch (Exception e)
			{
				var accountId = enterprisePropertyAccount?.EnterprisePropertyAccountId;
				if (string.IsNullOrEmpty(accountId))
				{
					accountId = oneOffPropertyAccount?.EnterprisePropertyAccountId;
				}
				return new Notification<ResultType>(Notification.ErrorFor("error saving property account " + accountId + " in raven " + e.Message))
				{
					Item = ResultType.Processed
				};
			}
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            return UpdateEnterprisePropertyAccountWithSuitInfo(request.SuitLastAction);
        }

        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.UpdateSuitLastActionAsync;
            public Request(SuitLastAction suitLastAction)
			{
				SuitLastAction = suitLastAction;
			}

			public SuitLastAction SuitLastAction { get; set; }
		}
	}
}