using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
    public class SubstantialListTemplateData : IXpertdocTemplateData
    {
        public IList<SubstantialListAccount> Accounts { get; set; } = new List<SubstantialListAccount>();
        public IList<SubstantialListOwner> Owners { get; set; } = new List<SubstantialListOwner>();
        public SubstantialListFormData FormData { get; set; }
        public string TemplateClassName { get; set; }
        public string TemplateDllPath { get; set; }
        public string OutputPath { get; set; }
	    public DateTime CurrentDate { get; set; }
    }
}