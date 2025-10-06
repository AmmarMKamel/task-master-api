using System;

namespace TaskMaster.API.DTOs.Tasks;

public class PaginatedTaskResponse
{
  public IEnumerable<TaskResponse> Tasks { get; set; } = [];
  public int TotalCount { get; set; }
}
