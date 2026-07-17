namespace WMS.Models;

public class PickingTask
{
    public int PickTaskId { get; set; }

    public int OrderId { get; set; }
    public SalesOrder? Order { get; set; }

    public int AssignedTo { get; set; }
    public User? AssignedToUser { get; set; }

    // Assigned / InProgress / Completed
    public string Status { get; set; } = "Assigned";

    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}
