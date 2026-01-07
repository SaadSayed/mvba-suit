using System.Collections.Generic;

using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCoPlaintiffListPageWrapper
    {
        private readonly List<string> _selectedIds = new List<string>();

        public SubcutaneousCoPlaintiffNewPageWrapper AddNew() => new SubcutaneousCoPlaintiffNewPageWrapper();

        public SubcutaneousCoPlaintiffListPageWrapper DownloadMailingAddressLabel()
        {
            SubcutaneousCoPlaintiffsControllerWrapper.PrintLabels(_selectedIds);
            return this;
        }

        public SubcutaneousCoPlaintiffListPageWrapper Check(string id)
        {
            _selectedIds.Add(id);
            return this;
        }
    }
}