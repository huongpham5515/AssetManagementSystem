using Capstone.Models;

public class ProcessApprovalDto
{
    public int RequestID { get; set; }
    public RequestStatus NewStatus { get; set; }
    public string? Comment { get; set; }
}