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

    /// <summary>True while he crawls in the shaft behind the wall of the cell.</summary>
    public bool HeroIsInTheShaft => SymbolUnderHim == LevelLayout.ShaftFloor || SymbolUnderHim == LevelLayout.Stones;

    /// <summary>True where no guard gets to: in the shaft, in the part that fell in, and in the tunnel he digs with the hole in front of it.</summary>
    public bool HeroIsBehindTheWall => HeroIsInTheShaft || SymbolUnderHim == LevelLayout.CollapsedFloor
        || SymbolUnderHim == LevelLayout.Sandbags || layout.IsDigTile(layout.TileAt(hero.position));

    private char SymbolUnderHim => layout.SymbolAt(layout.TileAt(hero.position));

    public override bool HeroIsThere => HeroIsBehindTheWall || (HeroIsInside && !way.IsBeingWorked);

    /// <summary>True for a tile of the cell.</summary>
    public bool Has(Vector2Int tile)
    {
        return Tiles.Contains(tile);
    }

    private HashSet<Vector2Int> Tiles => tiles ??= layout.CellTiles();
}
