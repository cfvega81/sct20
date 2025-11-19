namespace SCT.Common.Models.Settings
{
    public class CancelationModel
    {
        public int[] ToCancel { get; set; }
        public int[] ToPending { get; set; }
        public int[] ToReject { get; set; }
        public int[] ToActive { get; set; }
    }
}
