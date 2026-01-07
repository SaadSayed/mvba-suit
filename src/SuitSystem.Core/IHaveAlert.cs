
using JetBrains.Annotations;

namespace SuitSystem.Core
{
    public interface IHaveAlert : IUIModel
    {
        [NotNull]
        Alert Alert { get; set; }
    }
}