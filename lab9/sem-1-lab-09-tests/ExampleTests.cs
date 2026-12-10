using NUnit.Framework;
using System;

[TestFixture]
public class CharacterTests
{
    [Test]
    public void Constructor_Throws_WhenNameIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => new Character("", "Mage", 100, 1, 0, 50, 12, 5));
    }

    [Test]
    public void TakeDamage_Throws_WhenDamageIsNegative()
    {
        var player = new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5);
        Assert.Throws<ArgumentException>(() => player.TakeDamage(-10));
    }

    [Test]
    public void SpendGold_Throws_WhenNotEnoughGold()
    {
        var player = new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5);
        Assert.Throws<InvalidOperationException>(() => player.SpendGold(100));
    }

    [Test]
    public void AddExperience_IncreasesLevel()
    {
        var player = new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5);
        player.AddExperience(100);
        Assert.That(player.Level, Is.EqualTo(2));
    }
}