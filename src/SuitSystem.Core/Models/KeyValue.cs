using System;

using JetBrains.Annotations;

using Newtonsoft.Json;

using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Models
{
    [ExportTsInterface]
    [Serializable]
	public class KeyValue
	{
		public KeyValue(string key, string value, bool selected = false) : this(0, key, value, selected)
		{
            HasKey = true;
			Key = key;
			Value = value;
			Selected = selected;
		}

		public KeyValue(int id, string value, bool selected = false) : this(id, null, value, selected)
        {
            HasId = true;
        }
		public KeyValue(int id, string key, string value, bool selected = false)
        {
            HasKey = !string.IsNullOrEmpty(key);
            HasId = id > 0;
			Id = id;
			Key = key;
			Value = value;
			Selected = selected;
		}

		public KeyValue()
		{
		}

        [TsIgnore]
        [JsonIgnore]
        public bool HasId { get; private set; }

        [TsIgnore]
        [JsonIgnore]
        public bool HasKey { get; private set; }

        public string Key { get; set; }
		public int Id { get; set; }
		public string Value { get; set; }
		public string Description { get; set; }
		public bool Selected { get; set; }
		public int DisplayOrderNumber { get; set; }
		public bool Required { get; set; }
		public bool Disabled { get; set; }

        public static implicit operator SelectedValueWithKey([CanBeNull] KeyValue m) => new SelectedValueWithKey { Key = m?.Key };
        public static implicit operator SelectedValueWithId([CanBeNull] KeyValue m) => new SelectedValueWithId { Id = m?.Id??0 };
        public static implicit operator SelectedValueWithIdAndSelected([CanBeNull] KeyValue m) => new SelectedValueWithIdAndSelected { Id = m?.Id??0, Selected = m?.Selected??false};
    }
}