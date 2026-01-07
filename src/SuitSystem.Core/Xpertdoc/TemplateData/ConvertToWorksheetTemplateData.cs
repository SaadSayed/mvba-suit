using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[UsedImplicitly]
	public sealed class ConvertToWorksheetTemplateData : RequestHandler<ConvertToWorksheetTemplateData.Request, WorksheetTemplateData>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToWorksheetTemplateData(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<WorksheetTemplateData>
		{
			[NotNull]
			public IList<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
			[NotNull]
			public WorksheetFormData WorksheetFormData { get; }

			public Request([NotNull] IList<EnterprisePropertyAccount> enterprisePropertyAccounts, [NotNull] WorksheetFormData worksheetFormData)
			{
				EnterprisePropertyAccounts = enterprisePropertyAccounts;
				WorksheetFormData = worksheetFormData;
			}
		}

		private WorksheetTemplateData Convert(IList<EnterprisePropertyAccount> enterprisePropertyAccounts, WorksheetFormData worksheetFormData)
        {
            var account = enterprisePropertyAccounts.FirstOrDefault();
            var dataloadFileName = "";
            var dataloadFileDate = "";
            if (!(account is null))
            {
                var jurisdiction = _mediator.TryGetJurisdiction(account.JurisdictionKey);
                if (!(jurisdiction is null) && jurisdiction.HasDataloadKey)
                {
                    dataloadFileName = jurisdiction.DataLoadKey;
                    dataloadFileDate = jurisdiction.DataLoadFileDate.DisplayAs_9_23_1976();
                }
            }
			return new WorksheetTemplateData
			{
				WorkSheets = _mediator.Send(new ConvertToWorksheetList.Request(enterprisePropertyAccounts, worksheetFormData)).Result.ToList(),
                Dataload = dataloadFileName,
                DataloadDate = dataloadFileDate
			};
		}

		protected override WorksheetTemplateData Handle(Request request)
		{
			return Convert(request.EnterprisePropertyAccounts, request.WorksheetFormData);
		}
	}
}