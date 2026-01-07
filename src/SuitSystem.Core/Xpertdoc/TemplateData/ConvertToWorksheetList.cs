using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[UsedImplicitly]
	public sealed class ConvertToWorksheetList : RequestHandler<ConvertToWorksheetList.Request, IEnumerable<WorkSheet>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToWorksheetList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private IEnumerable<WorkSheet> Convert(ICollection<EnterprisePropertyAccount> enterprisePropertyAccounts, WorksheetFormData worksheetFormData)
		{
			var propertyAccountDataLoadEventCount = 1;
			var propertyAccountDataLoadEventSkippedCount = 0;
			foreach (var item in enterprisePropertyAccounts)
			{
				var taxRecords = item.TaxRecords;

				var propertyAccount = item.MapTo<EnterprisePropertyAccount>(); // don't change the original's calculations BUGZ 44663

				var workSheet = _mediator.Send(new ConvertToWorksheet.Request(propertyAccount, taxRecords, worksheetFormData)).Result;
				if (!workSheet.Pages.Any())
				{
					propertyAccountDataLoadEventSkippedCount++;
					continue;
				}

				if (propertyAccountDataLoadEventCount++ == enterprisePropertyAccounts.Count - propertyAccountDataLoadEventSkippedCount)
				{
					workSheet.AddPageBreak = false;
				}
				yield return workSheet;
			}
		}

		private IEnumerable<WorkSheet> Convert(ICollection<PropertyAccount> enterprisePropertyAccounts, WorksheetFormData worksheetFormData)
		{
			var propertyAccountDataLoadEventCount = 1;
			var propertyAccountDataLoadEventSkippedCount = 0;
			foreach (var item in enterprisePropertyAccounts)
			{
				var taxRecords = item.TaxRecords;

				var propertyAccount = item;

				var workSheet = _mediator.Send(new ConvertToWorksheet.Request(propertyAccount, taxRecords, worksheetFormData)).Result;
				if (!workSheet.Pages.Any())
				{
					propertyAccountDataLoadEventSkippedCount++;
					continue;
				}

				if (propertyAccountDataLoadEventCount++ == enterprisePropertyAccounts.Count - propertyAccountDataLoadEventSkippedCount)
				{
					workSheet.AddPageBreak = false;
				}
				yield return workSheet;
			}
		}

		protected override IEnumerable<WorkSheet> Handle(Request request)
		{
			if (!(request.EnterprisePropertyAccounts is null))
			{
				return Convert(request.EnterprisePropertyAccounts, request.WorksheetFormData);
			}

			return Convert(request.PropertyAccounts, request.WorksheetFormData);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<WorkSheet>>
        {
            public IList<PropertyAccount> PropertyAccounts { get; }
            public IList<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
            [NotNull]
            public WorksheetFormData WorksheetFormData { get; }

            public Request([NotNull] IList<EnterprisePropertyAccount> enterprisePropertyAccounts, [NotNull] WorksheetFormData worksheetFormData)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
                WorksheetFormData = worksheetFormData;
            }

            public Request([NotNull] IList<PropertyAccount> propertyAccounts, [NotNull] WorksheetFormData worksheetFormData)
            {
                PropertyAccounts = propertyAccounts;
                WorksheetFormData = worksheetFormData;
            }
        }
    }
}