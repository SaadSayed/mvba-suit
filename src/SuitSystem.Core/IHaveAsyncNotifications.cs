using System.Collections.Generic;

namespace SuitSystem.Core
{
    public interface IHaveAsyncNotifications
    {
        IList<Alert> AsyncNotifications { get; set; }
    }
}