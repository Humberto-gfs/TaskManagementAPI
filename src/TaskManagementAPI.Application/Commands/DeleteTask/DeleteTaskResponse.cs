namespace TaskManagementAPI.Application.Commands.DeleteTask;

public class DeleteTaskResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
