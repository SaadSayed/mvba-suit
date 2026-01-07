using System;

using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Models
{
    [ExportTsInterface]
    public class SelectedValueWithKey
    {
        [CanBeNull]
        public string Key { get; set; }
    }

    [ExportTsInterface]
    public class SelectedValueWithId
    {
        public int Id { get; set; }
    }

    public class SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber
    {
        public int Id { get; set; }
        public int InterventionAmendNumber { get; set; }
        public int PetitionAmendNumber { get; set; }
    }

    [ExportTsInterface]
    [Serializable]
    public class DropDownListItemModel : SelectedValueWithKey
    {
        public DropDownListItemModel(string key, string value)
        {
            Key = key;
            Value = value;
        }

        public DropDownListItemModel(int id, string value) : this(id.ToString(), value)
        {
        }

        /// <summary>
        /// for json deserialization
        /// </summary>
        public DropDownListItemModel()
        {
            Key = "";
            Value = "";
        }

        public string Value { get; set; }
    }
}