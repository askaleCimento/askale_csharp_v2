using System.Collections.Generic;

namespace AskalePortal.Data.ResponseModels
{
    public sealed class BulkApprovalProcessTemplateDto
    {
        public int typeId { get; set; }
        public int processCount { get; set; }
        public int? referenceProcessId { get; set; }
        public List<int> userIds { get; set; } = [];
        public bool allProcessesMatch { get; set; }
    }

    public sealed class BulkApprovalProcessApplyRequest
    {
        public int typeId { get; set; }
        public List<int>? userIds { get; set; } = [];
    }

    public sealed class BulkApprovalProcessApplyResultDto
    {
        public int affectedProcessCount { get; set; }
    }
}
