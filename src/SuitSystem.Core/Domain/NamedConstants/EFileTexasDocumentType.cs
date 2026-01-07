using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class EFileTexasDocumentType : NamedConstant<EFileTexasDocumentType>
    {
        public static readonly EFileTexasDocumentType Attachment = new EFileTexasDocumentType("attachment", "Attachment", "Attachments", x => x.Name == "Attachment");
        [DefaultKey]
        public static readonly EFileTexasDocumentType LeadDocument = new EFileTexasDocumentType("leaddocument", "Lead Document", "Lead Document", x => x.Name == "Lead Document");
        public static readonly EFileTexasDocumentType OtherDocument = new EFileTexasDocumentType("otherdocument", "Other Document", "_", x => !Attachment.IsMatch(x) && !LeadDocument.IsMatch(x));

        // ReSharper disable once MemberCanBePrivate.Global
        public Func<EFileTexasConfiguration, bool> IsMatch { get; }

        private EFileTexasDocumentType(string key, string description, string nameFromXml, Func<EFileTexasConfiguration, bool> isMatch)
        {
            Description = description;
            NameFromXml = nameFromXml;
            IsMatch = isMatch;
            Add(key, this);
        }

        public string Description { get; }
        public string NameFromXml { get; }
    }
}