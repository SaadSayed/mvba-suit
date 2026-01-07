using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AnswerListItemModel : SelectableListItem
    {
        public DateTime? AnswerDate { get; set; }
        public string AnswerType { get; set; }
    }
}