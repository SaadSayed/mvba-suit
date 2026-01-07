using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadVerifyModel : IHaveAlert
    {
        public string DataloadEventKey { get; set; }
        public DateTime? DataloadFileDate { get; set; }
        public string DataloadFileName { get; set; }
        public DateTime DateLoaded { get; set; }
        [RequiresNonNullValueForPersistence]
        public DateTime? DateReceived { get; set; }
        public List<DataloadErrorMessage> ErrorMessages { get; set; } = new List<DataloadErrorMessage>();
        public string FileName { get; set; }
        public bool IsManualEntry { get; set; }
        public DropDownListModel Jurisdiction { get; set; }
        public string LoadComments { get; set; }

        public List<DataloadLogEntry> Log { get; set; } = new List<DataloadLogEntry>();
        public DataloadNotification Notification { get; set; }
        public string Source { get; set; }
        public string Status { get; set; }
        public string TotalBaseTax { get; set; }
        public string TypeOfFile { get; set; }
        public string PurposeOfFile { get; set; }
        public string YearsInFile { get; set; }
        public SemanticDropDownListModel PrimaryOrSecondary { get; set; }
        public bool HaveDateLoaded { get; set; }
        public bool CanFilterLogEntries { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}