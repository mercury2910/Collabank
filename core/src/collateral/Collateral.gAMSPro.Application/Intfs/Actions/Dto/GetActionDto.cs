namespace Collateral.gAMSPro.Actions.Dto
{
    public class GetActionDto
    {
        public int Id { get; set; }
        public string ActionCode { get; set; }
        public string ActionName { get; set; }
        public bool RequiredReason { get; set; }
        public string Result { get; set; }
    }
}
