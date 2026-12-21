using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The hero's cell in a level where guards think. Anywhere in it he is where a prisoner should be, and nobody takes him,
/// unless he is busy with the stones in the wall. Behind the wall, in the shaft and after it, nobody sees him at all.
/// </summary>
public class HomeCell : HeroPlace
{
    [SerializeField] private Transform hero;
    [SerializeField] private LevelLayout layout;
    [SerializeField] private Crawling crawling;
    [SerializeField] private HiddenWay way;

    private HashSet<Vector2Int> tiles;

    /// <summary>True while he stands in the cell itself, and not in the shaft.</summary>
    public bool HeroIsInside => !crawling.IsInShaft && Tiles.Contains(layout.TileAt(hero.position));

    /// <summary>True while he is behind the wall: in the shaft, or in the part that fell in. No guard gets there.</summary>
    public bool HeroIsBehindTheWall => crawling.IsInShaft || layout.SymbolAt(layout.TileAt(hero.position)) == LevelLayout.CollapsedFloor;

    public override bool HeroIsThere => HeroIsBehindTheWall || (HeroIsInside && !way.IsBeingWorked);

    /// <summary>True for a tile of the cell.</summary>
    public bool Has(Vector2Int tile)
    {
        return Tiles.Contains(tile);
    }

    private HashSet<Vector2Int> Tiles => tiles ??= layout.CellTiles();
}
