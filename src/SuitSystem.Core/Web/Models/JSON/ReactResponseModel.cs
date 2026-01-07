using System.Collections.Generic;

using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class ReactResponseModel<T> : IHaveAsyncNotifications, IHaveAlert
    {
        public ReactResponseModel()
        {
        }

        public ReactResponseModel([CanBeNull] T item, [NotNull]  Alert alert)
        {
            Alert = alert;
            Item = item;
        }

        [TsNull, CanBeNull]
        public T Item { get; set; }

        [TsNotNull]
        public Alert Alert { get; set; } = Alert.Success("");

        [TsNotNull, NotNull]
        public IList<Alert> AsyncNotifications { get; set; } = new List<Alert>();
    }
    public class AngularResponseModel<T> : IHaveAlert
    {
        public AngularResponseModel()
        {
        }

        public AngularResponseModel([CanBeNull] T item, Alert alert)
        {
            Alert = alert;
            Item = item;
        }

        [CanBeNull]
        public T Item { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [ExportTsInterface, TsIgnoreBase]
    public class ReactResponseListModel<T> : IHaveAsyncNotifications, IHaveAlert
    {
        public ReactResponseListModel()
        {
            Items = new List<T>();
        }

        public ReactResponseListModel([CanBeNull] IList<T> items, Alert alert)
        {
            Alert = alert;
            Items = items?? new List<T>();
        }

        [TsNotNull]
        public IList<T> Items { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");

        [TsNotNull, NotNull]
        public IList<Alert> AsyncNotifications { get; set; } = new List<Alert>();
    }

    [ExportTsInterface, TsIgnoreBase]
    public class ReactPageableResponseListModel<T> : IHaveAsyncNotifications, IHaveAlert
    {
        public ReactPageableResponseListModel() : this(null, null, null)
        {
        }

        public ReactPageableResponseListModel([CanBeNull] IList<T> items, [CanBeNull] Pagination pagination, [CanBeNull] Alert alert)
        {
            Pagination = pagination;
            Alert = alert ?? Alert.Empty();
            Items = items ?? new List<T>();
        }

        [TsNotNull]
        public IList<T> Items { get; set; }

        public Alert Alert { get; set; }
        [TsNotNull, NotNull]
        public IList<Alert> AsyncNotifications { get; set; } = new List<Alert>();
        [TsNull, CanBeNull]
        public Pagination Pagination { get; set; }
    }
}