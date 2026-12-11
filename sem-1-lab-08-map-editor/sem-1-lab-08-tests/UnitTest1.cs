using NUnit.Framework;
using System.Numerics;

[TestFixture]
public class MapEditorTests
{
    [Test]
    public void MapClone_ShouldBeIndependent()
    {
        Map map = new Map(5, 5);
        map.Cells[0, 0] = new Cell { Symbol = '.' };

        Map snapshot = map.Clone();

        map.Cells[0, 0] = new Cell { Symbol = '#' };

        Assert.That(snapshot.Cells[0, 0].Symbol, Is.EqualTo('.'));
    }

    [Test]
    public void PlayerPosition_ChangesCorrectly()
    {
        Map map = new Map(5, 5);
        map.Player = new Player { Position = new Position { X = 2, Y = 2 } };

        Assert.That(map.Player.Position.X, Is.EqualTo(2));
        Assert.That(map.Player.Position.Y, Is.EqualTo(2));
    }
}