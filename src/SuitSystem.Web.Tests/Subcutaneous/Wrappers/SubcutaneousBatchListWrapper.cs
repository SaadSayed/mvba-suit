using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBatchListWrapper : SubcutaneousWrapperBase
	{
		private readonly List<string> _batchesToDelete = new List<string>();
		private Alert _result;

        public SubcutaneousBatchListWrapper AddBatchToDeleteList(string batchId)
		{
			_batchesToDelete.Add(batchId);
			return this;
		}

		public SubcutaneousBatchListWrapper DeleteMultipleBatches()
		{
			var request = new DeleteMultipleBatchesAngular.Request
            {
					ItemIds = _batchesToDelete
				};
			_result = SubcutaneousBatchesControllerWrapper.DeleteMultipleBatches(request).Alert;

			WriteToConsole("result of deleting Batch(es): " + _result.Text);

			_batchesToDelete.Clear();
			return this;
		}

		public SubcutaneousBatchListWrapper GotoBatchList()
		{
			return this;
		}
	}
}