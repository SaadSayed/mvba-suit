using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Actions.Wrappers
{
    public interface ITempDataWrapper
    {
        object this[string key] { [CanBeNull] get; [NotNull] set; }
        object ModelData { get; set; }
        bool ContainsKey(string key);
        void Remove(string key);
    }
}