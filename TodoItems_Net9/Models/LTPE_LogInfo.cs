namespace TodoItems_Net9.Models
{
    public class LTPE_LogInfo
    {
        public long LogInfoId { get; set; }
        public string ?LogInfoUserName { get; set; }
        public string ?LogInfoDescription { get; set; }

        public DateTime? LogInfoDateAndTime { get; set; } = DateTime.Now;
    }
}
