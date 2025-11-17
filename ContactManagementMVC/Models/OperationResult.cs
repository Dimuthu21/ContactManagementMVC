namespace ContactManagementMVC.Models
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public bool Duplicate { get; set; }
        public bool Conflict { get; set; }
        public string Message { get; set; }
    }
}
