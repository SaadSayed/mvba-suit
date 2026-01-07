using System.Collections.Generic;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class RadioButtonListModel : IHaveAlert
    {
        public bool? UseId { get; set; }
        public string SelectedKey { get; set; }
        public int SelectedId { get; set; }
        public List<KeyValue> Values { get; set; } = new List<KeyValue>();
        public Alert Alert { get; set; } = Alert.Success("");
    }

    public class SemanticRadioButtonListModel : IHaveAlert, IHaveSelectedKey
    {
        public bool UseId => false;
        public List<RadioButtonListItemModel> Values { get; set; } = new List<RadioButtonListItemModel>();
        public Alert Alert { get; set; } = Alert.Success("");
        public string SelectedKey { get; set; }
    }

    public class RadioButtonListRequestModelHavingSelectedKey : IHaveSelectedKey
    {
        public string SelectedKey { get; set; }
    }

    public interface IHaveSelectedKey
    {
        string SelectedKey { get; set; }
    }
}