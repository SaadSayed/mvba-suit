using System;

namespace SuitSystem.Core.Web.Models.JSON
{
    [Serializable]

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class RemoveEarlyJudgmentsFromAccountsResult : IHaveAlert
    {
        public Alert Alert { get; set; } = Alert.Success("");
    }
}