using System.Collections.Generic;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface, TsIgnoreBase]
    public class WorkingSetListModel : IHaveAlert
    {
        public AddWorkingSetModel AddWorkingSet { get; set; } = new AddWorkingSetModel();
        public AddReactWorkingSetModel AddReactWorkingSet { get; set; } = new AddReactWorkingSetModel();
        public List<WorkingSetListItemModel> Items { get; set; } = new List<WorkingSetListItemModel>();
        public ShareWorkingSetsWithUserModel ShareWorkingSetsWithUser { get; set; } = new ShareWorkingSetsWithUserModel();
        public int TotalCount { get; set; }
        public RadioButtonListModel DefaultWorkingSet { get; set; } = new RadioButtonListModel();
        public RadioButtonListModel WorkingSets { get; set; } = new RadioButtonListModel();
        public int DefaultWorkingSetId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}