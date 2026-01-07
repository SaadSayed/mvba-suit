using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Models
{

    public class DataloadNotificationRequest
    {
        public string Message { get; set; }
        public string Subject { get; set; }

        public MultiSelectRequestModelHavingSelectedValuesWithId Users { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
    }
}