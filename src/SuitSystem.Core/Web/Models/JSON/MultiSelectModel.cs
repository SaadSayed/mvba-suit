using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class MultiSelectModel : IHaveAlert
    {
        public IList<KeyValue> SelectedValues { get; set; } = new List<KeyValue>();
        public IList<KeyValue> Values { get; set; } = new List<KeyValue>();
        public Alert Alert { get; set; } = Alert.Success("");
    }

    public class MultiSelectRequestModelHavingSelectedValuesWithId
    {
        public IList<SelectedValueWithId> SelectedValues { get; set; } = new List<SelectedValueWithId>();

        public IList<int> ToList()
        {
            return SelectedValues.Select(x => x.Id).ToList();
        }
    }

    [ExportTsInterface]
    public class MultiSelectRequestModelHavingSelectedValuesWithKey
    {
        public IList<SelectedValueWithKey> SelectedValues { get; set; } = new List<SelectedValueWithKey>();

        public IList<string> ToList()
        {
            return SelectedValues.Select(x => x.Key).ToList();
        }
    }
}