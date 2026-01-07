using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.Converters.Common
{
    public class SpecificStatisticTypes
    {
        public List<KeyValue> SuitStatusTypes { get; set; } = new List<KeyValue>();
        public List<KeyValue> SuitDocumentTypes { get; set; } = new List<KeyValue>();
        public List<KeyValue> SuitLetterTypes { get; set; } = new List<KeyValue>();
        public List<KeyValue> BankruptcyDocumentTypes { get; set; } = new List<KeyValue>();
        public List<KeyValue> BankruptcyStatusTypes { get; set; } = new List<KeyValue>();
        public List<KeyValue> LetterTemplateTypes { get; set; } = new List<KeyValue>();
    }
}