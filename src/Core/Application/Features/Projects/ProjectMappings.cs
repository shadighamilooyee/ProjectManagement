using Domain.Dtos;
using Domain.Entities;

namespace Application.Features.Projects;

public static class ProjectMappings
{
    public static ProjectDto ToDto(this Project project)
        => new(project.Id, project.Name, project.Description, project.TeamId, project.CreatedByUserId, project.CreatedAtUtc);
}
