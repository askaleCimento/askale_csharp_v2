namespace AskalePortal.Data.RequestModel
{
    public class ChangeApproverDto
    {
        public int userOld { get; set; }
        public int userNew { get; set; }
        public List<int> listCompanyIds { get; set; } = [];
    }
}
