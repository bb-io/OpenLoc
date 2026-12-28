using System.Reflection;
using Apps.OpenLoc.Models.Dtos;
using Apps.OpenLoc.Models.Responses;
using Blackbird.Applications.Sdk.Common;
using Newtonsoft.Json;

namespace Tests.OpenLoc;

[TestClass]
public class JobResponseTests
{
    [TestMethod]
    public void WorkflowStepId_IsNotPresentedAsJobId()
    {
        Assert.AreEqual("Job ID", DisplayName<JobResponse>(nameof(JobResponse.JobId)));
        Assert.AreEqual("Workflow step ID", DisplayName<WorkflowStepResponse>(nameof(WorkflowStepResponse.JobId)));
    }

    [TestMethod]
    public void JobId_IsReturnedWhenJobHasNoCurrentWorkflowStep()
    {
        var job = Deserialize("""{"id":7,"project_id":42,"workflow_step":null}""");
        Assert.AreEqual("7", job.JobId);
        Assert.IsNull(job.WorkflowStep);
    }

    [TestMethod]
    public void WorkflowStepId_IsKeptSeparateFromJobId()
    {
        var job = Deserialize("""{"id":7,"project_id":42,"workflow_step":{"id":99,"name":"Translation"}}""");
        Assert.AreEqual("7", job.JobId);
        Assert.AreEqual("99", job.WorkflowStep!.JobId);
    }

    private static JobResponse Deserialize(string json) => new(JsonConvert.DeserializeObject<JobDto>(json)!);

    private static string? DisplayName<T>(string property) =>
        typeof(T).GetProperty(property)!.GetCustomAttribute<DisplayAttribute>()!.Name;
}
