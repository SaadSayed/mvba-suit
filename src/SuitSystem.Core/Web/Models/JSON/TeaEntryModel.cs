using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TeaEntryModel
    {
        public TeaEntryModel(int value, int year)
        {
            Value = value;
            Year = year;
        }

        [UsedImplicitly]
        public TeaEntryModel()
        {
        }

        public int Value { get; set; }
        public int Year { get; set; }
    }
}