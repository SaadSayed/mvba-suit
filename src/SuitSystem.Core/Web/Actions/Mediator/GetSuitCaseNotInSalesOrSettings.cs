using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{

	[UsedImplicitly]
	public sealed class GetSuitCaseNotInSalesOrSettings : RequestHandler<GetSuitCaseNotInSalesOrSettings.Request, bool>
	{

		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetSuitCaseNotInSalesOrSettings(
			IRepository repository)
		{
			_repository = repository;
		}
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<bool>
		{
			public Request(int caseId)
			{
				CaseId = caseId;
			}

			public int CaseId { get; }
		}

		protected override bool Handle(Request request)
		{
			return CaseNotInSalesOrSettings(request.CaseId);
		}

		private bool CaseNotInSalesOrSettings(int caseId)
		{
			var isInSale = _repository.ExecuteScalar(new CountSalesWithCaseScalarQuery(caseId)) > 0;
			if (isInSale)
			{
				return false;
			}
			var isInSetting = _repository.ExecuteScalar(new CountSettingsWithCaseScalarQuery(caseId)) > 0;
			if (isInSetting)
			{
				return false;
			}
			return true;
		}
	}
}