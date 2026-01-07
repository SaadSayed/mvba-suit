using System.Collections.Generic;

using SuitSystem.Core.Common;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class MenuModel : UserAuthorizationModel
    {
        public MenuModel()
        {
            Message = Message.Empty;
            Permission = new PermissionModel();
            BatchList = new BatchListModel();
            WorkingSetList = new WorkingSetListModel();
            AddBatch = new AddBatchModel();
            AddWorkingSet = new AddWorkingSetModel();
            PageSize = new DropDownListModel();
            SuitType = new SemanticRadioButtonListModel();
            SuitTypes = new SemanticRadioButtonListModel();
            SelectedSuitType = Domain.NamedConstants.SuitType.Suit.Key;
            SaleSearchTerms = new List<string>();
            SettingSearchTerms = new List<string>();
        }

        public BatchListModel BatchList { get; set; }
        public DropDownListModel PageSize { get; set; }
        public WorkingSetListModel WorkingSetList { get; set; }
        public AddBatchModel AddBatch { get; set; }
        public AddWorkingSetModel AddWorkingSet { get; set; }
        public SemanticRadioButtonListModel SuitType { get; set; }
        public SemanticRadioButtonListModel SuitTypes { get; set; }
        public string SelectedSuitType { get; set; }
        public IList<string> SaleSearchTerms { get; set; }
        public IList<string> SettingSearchTerms { get; set; }
        public Message Message { get; set; }
    }
}