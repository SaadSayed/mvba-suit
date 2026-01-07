using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class RequireExcludeNone : NamedConstant<RequireExcludeNone>
    {
        [DefaultKey]
        public static readonly RequireExcludeNone None = new RequireExcludeNone("none", "None", 31);
        public static readonly RequireExcludeNone Require = new RequireExcludeNone("require", "Require", 2);
        public static readonly RequireExcludeNone Exclude = new RequireExcludeNone("exclude", "Exclude", 3);

        private RequireExcludeNone(string key, string description, int displayOrderNumber)
        {
            Add(key, this);
            Description = description;
            DisplayOrderNumber = displayOrderNumber;
        }

        public string Description { get; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public int DisplayOrderNumber { get; }
    }
}