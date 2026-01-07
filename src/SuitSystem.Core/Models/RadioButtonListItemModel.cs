using System;

namespace SuitSystem.Core.Models
{
    [Serializable]
    public class RadioButtonListItemModel
    {
        public RadioButtonListItemModel(string key, string value)
        {
            Key = key;
            Value = value;
        }
        
        /// <summary>
        /// for json deserialization
        /// </summary>
        public RadioButtonListItemModel()
        {
        }

        public string Key { get; set; }
        public string Value { get; set; }
    }
}