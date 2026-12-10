using NUnit.Framework;
using System;

[TestFixture]
public class InventoryTests
{
    [Test]
    public void OperatorPlus_CombinesStacks()
    {
        var a = new ItemStack("Камень", 25);
        var b = new ItemStack("Камень", 40);
        var result = a + b;
        Assert.That(result.Count, Is.EqualTo(65));
    }

    [Test]
    public void OperatorPlus_ThrowsOnDifferentItems()
    {
        var a = new ItemStack("Камень", 25);
        var b = new ItemStack("Факел", 40);
        Assert.Throws<InvalidOperationException>(() => { var c = a + b; });
    }

    [Test]
    public void SplitWithOverflow_WorksCorrectly()
    {
        var a = new ItemStack("Камень", 700);
        var b = new ItemStack("Камень", 500);
        var combined = a + b;
        var parts = combined.SplitWithOverflow(999);

        Assert.That(parts.Count, Is.EqualTo(2));
        Assert.That(parts[0].Count, Is.EqualTo(999));
        Assert.That(parts[1].Count, Is.EqualTo(201));
    }
}