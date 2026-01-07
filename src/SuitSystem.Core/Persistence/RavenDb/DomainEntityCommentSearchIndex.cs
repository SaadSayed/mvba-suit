using System;
using System.Collections.Generic;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Uploads;

namespace SuitSystem.Core.Persistence.RavenDb
{
    public class DomainEntityCommentSearchIndex : AbstractIndexCreationTask<RavenDomainEntityComment, DomainEntityCommentSearchIndex.CommentRow>
    {
        public DomainEntityCommentSearchIndex()
        {
            Map = comments =>
                from comment in comments
                select new CommentRow
                {
                    Id = comment.Id,
                    ClientContext = comment.ClientContext,
                    CreateDate = comment.CreateDate,
                    CreatedBy = comment.CreatedBy,
                    DomainId = comment.DomainId,
                    DeletedDate = comment.DeletedDate,
                    DeletedBy = comment.DeletedBy,
                    Status = comment.Status,
                    Text = comment.Text,
                    Type = comment.Type,
                    Version = comment.Version
                };

            Index(x => x.ClientContext, FieldIndexing.No); // we don't use it for searching
            Store(x => x.ClientContext, FieldStorage.Yes); // we do need it for populating an object

            Index(x => x.CreateDate, FieldIndexing.Search);
            Store(x=>x.CreatedBy, FieldStorage.No);
            Store(x=>x.DomainId, FieldStorage.No);
            Store(x=>x.Id, FieldStorage.No);
        }

        public class CommentRow
        {
            private DateTime _createDate;
            private DateTime? _deletedDate;
            public string Id { get; set; }
            public IList<KeyAndDescription> ClientContext { get; set; }
            public DateTime CreateDate
            {
                get => _createDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _createDate = value;
            }
            public string CreatedBy { get; set; }
            public string DomainId { get; set; }
            public DateTime? DeletedDate
            {
                get => _deletedDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _deletedDate = value;
            }
            public string DeletedBy { get; set; }
            public string Status { get; set; }
            public string Text { get; set; }
            public string Type { get; set; }
            public string Version { get; set; }
        }
    }
}