using NUnit.Framework;

[TestFixture]
public class MonitorTests
{
    [Test]
    public void RenderGraph_HasTwentyColumns()
    {
        Assert.That(Program.RenderGraph(new[] { 0, 50, 100 }).Length, Is.EqualTo(20));
    }
}