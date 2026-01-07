using System.Collections.Generic;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class BatchListModel : IHaveAlert
    {
        public AddBatchModel AddBatch { get; set; } = new AddBatchModel();
        public List<BatchListItemModel> Items { get; set; } = new List<BatchListItemModel>();
        public RadioButtonListModel DefaultBatch { get; set; } = new RadioButtonListModel();
        public int TotalCount { get; set; }
        public string Id { get; set; }
        public RadioButtonListModel Batches { get; set; } = new RadioButtonListModel();
        public string DefaultBatchId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}