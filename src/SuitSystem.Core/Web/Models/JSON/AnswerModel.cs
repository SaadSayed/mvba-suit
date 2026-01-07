using System;
using System.Collections.Generic;

using SuitSystem.Core.Common;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AnswerModel : IHaveValidation, IHaveAlert, IHaveMessage
    {
        public DateTime? AnswerDate { get; set; }
        public DateTime? AdLitemAppointmentDate { get; set; }
        public SemanticDropDownListModel AnswerType { get; set; }
        public AttorneyAngularModel Attorney { get; set; } = new AttorneyAngularModel();
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
        public int CaseId { get; set; }
        public List<KeyValue> AnswerDefendants { get; set; } = new List<KeyValue>();
        public string Id { get; set; }
        public string CaseDetails { get; set; }
        public bool EFilingEnabledForCaseCounty { get; set; }
        public bool IsDeactivated { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }

        public string GetAttorneyKey()
        {
            return new CaseAttorney.CaseAttorneyKey(Attorney?.BarNumber, CaseId, Attorney?.Name).ToString();
        }
    }
}