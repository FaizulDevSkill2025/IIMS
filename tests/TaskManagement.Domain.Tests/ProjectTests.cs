using TaskManagement.Domain.Common;
using TaskManagement.Domain.Projects;
using Xunit;

namespace TaskManagement.Domain.Tests;

public class ProjectTests
{
    [Fact]
    public void Create_trims_the_name() =>
        Assert.Equal("Website", Project.Create(" Website ", null, DateTimeOffset.UnixEpoch).Name);

    [Fact]
    public void Update_rejects_a_blank_name()
    {
        var project = Project.Create("Website", null, DateTimeOffset.UnixEpoch);

        Assert.Throws<DomainException>(() => project.UpdateDetails(" ", null));
        Assert.Equal("Website", project.Name);
    }
}
