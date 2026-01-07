using System.Diagnostics.CodeAnalysis;

using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    public class PreviousNext
    {
        public PreviousNext(int id, string value, bool show)
        {
            Id = id;
            Value = value;
            Show = show;
        }

        public PreviousNext(string key, string value, bool show)
        {
            Key = key;
            Value = value;
            Show = show;
        }

        [UsedImplicitly]
        public PreviousNext()
        {
        }

        public int Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public bool Show { get; set; }
        public bool UseId => Id > 0;
    }

}