using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class SelectedValueWithIdOrKey
    {
        public int Id { get; set; }
        public string Key { get; set; }
    }

    public class DropDownListRequestModelHavingSelectedValueWithIdOrKey
    {
        public SelectedValueWithIdOrKey SelectedValue { get; set; }
    }

    [ExportTsInterface]
    public class DropDownListRequestModelHavingSelectedValueWithId
    {
        [TsNull][CanBeNull]
        public SelectedValueWithId SelectedValue { get; set; }
    }

    [ExportTsInterface]
    public class SelectedValueWithKeyAndSelected
    {
        public string Key { get; set; }
        public bool Selected { get; set; }
    }

    public class SelectedValueWithIdAndSelected
    {
        public int Id { get; set; }
        public bool Selected { get; set; }
    }

    public class DropDownListRequestModelHavingSelectedValueWithIdAndSelected
    {
        public SelectedValueWithIdAndSelected SelectedValue { get; set; }
    }


    [ExportTsInterface, TsIgnoreBase]
    public class DropDownListModel : IHaveAlert
    {
        public DropDownListModel()
        {
            Values = new List<KeyValue>();
            UseId = null;
        }

        public DropDownListModel(IList<KeyValue> values)
        {
            Values = values;
        }

        [TsNull, CanBeNull]
        public KeyValue SelectedValue { get; set; }
        public IList<KeyValue> Values { get; set; }
        public bool? UseId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");

        public static implicit operator DropDownListRequestModelHavingSelectedValueWithKey(DropDownListModel m) => new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = m?.SelectedValue };
        public static implicit operator DropDownListRequestModelHavingSelectedValueWithId(DropDownListModel m) => new DropDownListRequestModelHavingSelectedValueWithId { SelectedValue = m?.SelectedValue };
    }

    public class DropDownListRequestModelHavingSelectedValueWithKey
    {
        [TsNull, CanBeNull]
        public SelectedValueWithKey SelectedValue { get; set; }
    }

    [ExportTsInterface]
    public class SemanticDropDownListModel
    {
        public SemanticDropDownListModel()
        {
            Values = new List<DropDownListItemModel>();
            SelectedValue = null;
        }

        public SemanticDropDownListModel(IList<DropDownListItemModel> values)
        {
            Values = values;
        }

        public SemanticDropDownListModel(DropDownListModel<DropDownListItemModel> source)
        {
            Values = source.Values;
            SelectedValue = source.SelectedValue;
        }

        [TsNull, CanBeNull]
        public DropDownListItemModel SelectedValue { get; set; }
        public IList<DropDownListItemModel> Values { get; set; }
        public static implicit operator DropDownListRequestModelHavingSelectedValueWithKey(SemanticDropDownListModel m) => new DropDownListRequestModelHavingSelectedValueWithKey { SelectedValue = m?.SelectedValue };
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DropDownListModel<T> : IHaveAlert
    {
        public T SelectedValue { get; set; }
        public List<T> Values { get; set; } = new List<T>();
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [ExportTsInterface]
    public class ListItem
    {
        public ListItem(int id, string displayText)
            : this(id.ToString(), displayText)
        {
        }

        public ListItem(string identifier, string displayText)
        {
            Identifier = identifier;
            DisplayText = displayText;
        }

        public ListItem()
        {
            // for json
        }

        [TsNotNull, NotNull]
        public string Identifier { get; set; } = "";
        [TsNotNull, NotNull]
        public string DisplayText { get; set; } = "";
    }

    [ExportTsInterface]
    public class ListModel : IHaveAlert
    {
        public ListModel(DropDownListModel<DropDownListItemModel> dropDownListModel, Alert alert = null)
            : this(dropDownListModel.Values, alert)
        {
        }

        public ListModel(SemanticDropDownListModel dropDownListModel, Alert alert = null)
            : this(dropDownListModel.Values, alert)
        {
        }

        public ListModel(IEnumerable<KeyValue> values, Alert alert = null)
        : this(values.Select(x => x.HasKey ? new ListItem(x.Key, x.Value) : new ListItem(x.Id, x.Value)).ToList(), alert)
        {
        }

        public ListModel(IEnumerable<DropDownListItemModel> values, Alert alert = null)
        : this(values.Select(x => new ListItem(x.Key, x.Value)).ToList(), alert)
        {
        }

        public ListModel(IEnumerable<ListItem> listItems, Alert alert = null)
        {
            Values = listItems.ToList();
            Alert = alert ?? Alert.Empty();
        }

        public ListModel()
        {
            // for Json
        }

        public IList<ListItem> Values { get; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [ExportTsInterface]
    public class StringListModel
    {
        public StringListModel(IEnumerable<string> values)
        {
            Values = values.ToList();
        }

        public StringListModel()
        {
            // for Json
        }

        public IList<string> Values { get; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}