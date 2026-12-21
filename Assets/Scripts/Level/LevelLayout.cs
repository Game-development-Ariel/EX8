using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The map of one level as text: every character is one tile. The level builder reads it and builds the 3D tunnel.
/// It is an asset, so a new level is a new asset and not new code. One legend is shared by all the levels.
///
/// Solid tiles (nothing walks through them):
///  #  rock wall          C V  a security camera on the wall          T  tally marks scratched on the wall
/// Floor tiles. The floor's letter says which area it belongs to:
///  .  floor (the cell, or a corridor)      o  the junction outside the cell      r  the guards' room      s  the storeroom      e  the electrical room
///  h  the big hall      u  the part that fell in      f  the low shaft, where the hero crawls
/// Things on the floor:
///  @  where the hero wakes up (without it, he wakes up on the mattress)      S  the mattress
///  N  the journal      D  the cell door      d  the electrical room's door      W  water      F  food
///  L  floor with a bulb above it      M  a broken lamp      K  the bucket      P  a puddle
///  H  a hiding place      B  sandbags      c  a cable      g  where a guard sits
///  x  rubble (slow to cross)      m  a memory of the family
///  j  loose stones that close the shaft      b  a pile of crates      t  a low table, which is seen over
///  k  the hero's box of food      i  the folding spade
/// The tunnel the hero digs:
///  =  already dug      ~  earth not dug yet      Y  the root that blocks the last meter      O  the way out
///
/// The guards' routes are not on the map: they are a list of tiles in <see cref="guards"/>, so a level can have many guards.
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Level Layout")]
public class LevelLayout : ScriptableObject
{
    public const char Wall = '#';
    public const char CameraOne = 'C';
    public const char CameraTwo = 'V';
    public const char TallyMarks = 'T';

    public const char Floor = '.';
    public const char GuardRoomFloor = 'r';
    public const char StoreroomFloor = 's';
    public const char ElectricalRoomFloor = 'e';
    public const char HallFloor = 'h';
    public const char CollapsedFloor = 'u';
    public const char ClearedFloor = 'v';
    public const char ShaftFloor = 'f';
    public const char JunctionFloor = 'o';

    public const char HeroStart = '@';
    public const char Mattress = 'S';
    public const char Journal = 'N';
    public const char Door = 'D';
    public const char InnerDoor = 'd';
    public const char Water = 'W';
    public const char Food = 'F';
    public const char Bulb = 'L';
    public const char BrokenLamp = 'M';
    public const char Bucket = 'K';
    public const char Puddle = 'P';
    public const char Hiding = 'H';
    public const char Sandbags = 'B';
    public const char Cable = 'c';
    public const char GuardSeat = 'g';
    public const char Rubble = 'x';
    public const char Memory = 'm';
    public const char Stones = 'j';
    public const char Crates = 'b';
    public const char LowTable = 't';
    public const char FoodBox = 'k';
    public const char Spade = 'i';

    public const char Dug = '=';
    public const char Earth = '~';
    public const char Root = 'Y';
    public const char WayOut = 'O';

    // Every character a map may use. A character that is not here is a typo, and a test looks for it.
    private const string Legend = "#CVT.orsehufvN@SDdWFLMKPHBcgxmjbtki=~YO";
    private const string SolidSymbols = "#CVT";
    private const string DigSymbols = "=~YO";
    // A person can't stand here: earth and a root that were not dug yet, stones, crates and a table.
    private const string BlockedSymbols = "~Yjbt";
    // A guard never walks here: the hero's own ways, and the tiles that a thing fills.
    private const string NotForGuards = "=~YOfjbtSkFWBKu";
    private const string FloorSymbols = ".orsehufv";
    private const int WallsOfNiche = 3;

    // North, east, south and west, as (column, row) steps. Row 0 is the north side.
    private static readonly Vector2Int[] Sides = { new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(-1, 0) };

    /// <summary>How a floor tile sits between walls: in the open, or in a passage one tile wide along X or along Z.</summary>
    public enum Passage
    {
        Open,
        AlongX,
        AlongZ,
    }

    [Tooltip("The rows of the map. Row 0 is the north side. All the rows have the same length")]
    public string[] rows = new string[0];

    [Tooltip("The side of one tile, in meters")]
    public float tileSize = 1.5f;

    [Tooltip("The height of the walls, in meters")]
    public float wallHeight = 2.5f;

    [Tooltip("True for corridors with a flat ceiling and concrete frames. False for arched corridors with a pipe and a cable")]
    public bool flatCorridors;

    [Tooltip("The rooms that are higher or lower than the walls' height, by the letter of their floor")]
    public List<RoomHeight> roomHeights = new List<RoomHeight>();

    [Tooltip("The guards, each with his own route over the map")]
    public List<GuardRoute> guards = new List<GuardRoute>();

    public int RowCount => rows.Length;
    public int ColumnCount => rows.Length == 0 ? 0 : rows[0].Length;

    /// <summary>The four steps to the tiles next to a tile: north, east, south, west.</summary>
    public static IReadOnlyList<Vector2Int> FourSides => Sides;

    /// <summary>The symbol at a column and row. Anything outside the map counts as wall.</summary>
    public char SymbolAt(int column, int row)
    {
        if (row < 0 || row >= rows.Length || column < 0 || column >= rows[row].Length)
        {
            return Wall;
        }
        return rows[row][column];
    }

    public char SymbolAt(Vector2Int tile)
    {
        return SymbolAt(tile.x, tile.y);
    }

    /// <summary>True for rock, and for the wall tiles that carry something (a camera, tally marks).</summary>
    public bool IsWall(int column, int row)
    {
        return SolidSymbols.IndexOf(SymbolAt(column, row)) >= 0;
    }

    public bool IsWall(Vector2Int tile)
    {
        return IsWall(tile.x, tile.y);
    }

    public bool IsDoor(int column, int row)
    {
        char symbol = SymbolAt(column, row);
        return symbol == Door || symbol == InnerDoor;
    }

    /// <summary>True for the tiles of the tunnel the hero digs: dug, not dug yet, the root and the way out.</summary>
    public bool IsDigTile(Vector2Int tile)
    {
        return DigSymbols.IndexOf(SymbolAt(tile)) >= 0;
    }

    /// <summary>True where a person can stand: not a wall, not earth that has not been dug yet, and not a thing that fills the tile.</summary>
    public bool IsWalkable(Vector2Int tile)
    {
        return !IsWall(tile) && BlockedSymbols.IndexOf(SymbolAt(tile)) < 0;
    }

    /// <summary>True where a guard may walk: not in the hero's own low ways, and not through his things.</summary>
    public bool IsForGuards(Vector2Int tile)
    {
        return !IsWall(tile) && NotForGuards.IndexOf(SymbolAt(tile)) < 0;
    }

    /// <summary>
    /// The height of the ceiling over a tile. The letter of the floor says it. A tile with a thing on it (food, crates)
    /// is as high as the first floor next to it, so the food in the storeroom has the storeroom's ceiling.
    /// </summary>
    public float HeightAt(Vector2Int tile)
    {
        if (HeightOf(SymbolAt(tile), out float height))
        {
            return height;
        }
        foreach (Vector2Int side in Sides)
        {
            if (HeightOf(SymbolAt(tile + side), out height))
            {
                return height;
            }
        }
        return wallHeight;
    }

    private bool HeightOf(char symbol, out float height)
    {
        foreach (RoomHeight room in roomHeights)
        {
            if (room.symbol.IndexOf(symbol) >= 0)
            {
                height = room.height;
                return true;
            }
        }
        height = wallHeight;
        return FloorSymbols.IndexOf(symbol) >= 0;
    }

    /// <summary>The height of the highest room. The boxes that stop the hero at the walls are this high.</summary>
    public float TallestRoom
    {
        get
        {
            float tallest = wallHeight;
            foreach (RoomHeight room in roomHeights)
            {
                tallest = Mathf.Max(tallest, room.height);
            }
            return tallest;
        }
    }

    /// <summary>The tile under a place in the world: the opposite of TileCenter.</summary>
    public Vector2Int TileAt(Vector3 place)
    {
        return new Vector2Int(Mathf.RoundToInt(place.x / tileSize), Mathf.RoundToInt(-place.z / tileSize));
    }

    /// <summary>True if one of the 8 tiles around this place is not a wall. A wall deep inside the rock is never seen.</summary>
    public bool TouchesFloor(int column, int row)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (!IsWall(column + dx, row + dy))
                {
                    return true;
                }
            }
        }
        return false;
    }

    /// <summary>A passage has walls on two opposite sides and is open at one end at least. Anything else is open.</summary>
    public Passage PassageAt(int column, int row)
    {
        bool wallNorth = IsWall(column, row - 1);
        bool wallSouth = IsWall(column, row + 1);
        bool wallEast = IsWall(column + 1, row);
        bool wallWest = IsWall(column - 1, row);
        if (wallNorth && wallSouth && !(wallEast && wallWest))
        {
            return Passage.AlongX;
        }
        if (wallEast && wallWest && !(wallNorth && wallSouth))
        {
            return Passage.AlongZ;
        }
        return Passage.Open;
    }

    /// <summary>The first side (north, east, south, west) of a tile that has a wall, or zero if no side has one.</summary>
    public Vector2Int FirstWallSide(Vector2Int tile)
    {
        foreach (Vector2Int side in Sides)
        {
            if (IsWall(tile + side))
            {
                return side;
            }
        }
        return Vector2Int.zero;
    }

    /// <summary>True for a dead end: a tile with walls on three sides. The rock itself hides whoever stands in it.</summary>
    public bool IsNiche(Vector2Int tile)
    {
        int walls = 0;
        foreach (Vector2Int side in Sides)
        {
            walls += IsWall(tile + side) ? 1 : 0;
        }
        return walls >= WallsOfNiche;
    }

    /// <summary>
    /// The wall that a person who stands on this tile looks at. In a niche it is the back wall, across from the way in.
    /// Anywhere else it is the closest wall in a straight line, but not the first wall of the tile: the hiding crates stand there.
    /// </summary>
    public Vector2Int WallToLookAt(Vector2Int tile)
    {
        bool isNiche = IsNiche(tile);
        Vector2Int crates = isNiche ? Vector2Int.zero : FirstWallSide(tile);
        for (int steps = 1; steps < Mathf.Max(RowCount, ColumnCount); steps++)
        {
            foreach (Vector2Int side in Sides)
            {
                bool isSideOfNiche = isNiche && IsWall(tile - side);
                if (side != crates && !isSideOfNiche && IsWall(tile + side * steps))
                {
                    return tile + side * steps;
                }
            }
        }
        return tile;
    }

    /// <summary>The first side of a wall tile that faces a tile one can stand on, or zero. A camera or a drawing on the wall faces that way.</summary>
    public Vector2Int FirstOpenSide(Vector2Int wallTile)
    {
        foreach (Vector2Int side in Sides)
        {
            if (!IsWall(wallTile + side))
            {
                return side;
            }
        }
        return Vector2Int.zero;
    }

    /// <summary>
    /// The world position of the middle of a tile, on the floor.
    /// Columns go along X. Rows go down in the text but north is +Z in the world, so the row is flipped.
    /// </summary>
    public Vector3 TileCenter(int column, int row)
    {
        return new Vector3(column * tileSize, 0f, -row * tileSize);
    }

    public Vector3 TileCenter(Vector2Int tile)
    {
        return TileCenter(tile.x, tile.y);
    }

    /// <summary>The place in the world of a point on the map that is not the middle of a tile, like (28.5, 4.1).</summary>
    public Vector3 PlaceOf(Vector2 point)
    {
        return new Vector3(point.x * tileSize, 0f, -point.y * tileSize);
    }

    /// <summary>A step on the map (a side) as a direction in the world. A step down the rows is south, which is -Z.</summary>
    public static Vector3 WorldDirection(Vector2Int side)
    {
        return new Vector3(side.x, 0f, -side.y);
    }

    /// <summary>Every place in the map that has this symbol, as (column, row), from the top row down.</summary>
    public List<Vector2Int> FindAll(char symbol)
    {
        var places = new List<Vector2Int>();
        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == symbol)
                {
                    places.Add(new Vector2Int(column, row));
                }
            }
        }
        return places;
    }

    /// <summary>Where the hero wakes up: the '@' if the map has one, and the mattress if not.</summary>
    public Vector2Int HeroStartTile()
    {
        List<Vector2Int> start = FindAll(HeroStart);
        return start.Count > 0 ? start[0] : FindAll(Mattress)[0];
    }

    /// <summary>The characters in the map that are not in the legend, each once. An empty list means the map is fine.</summary>
    public List<char> UnknownSymbols()
    {
        var unknown = new List<char>();
        foreach (string row in rows)
        {
            foreach (char symbol in row)
            {
                if (Legend.IndexOf(symbol) < 0 && !unknown.Contains(symbol))
                {
                    unknown.Add(symbol);
                }
            }
        }
        return unknown;
    }

    /// <summary>The numbers of the rows that are not as long as the first row. An empty list means the map is a rectangle.</summary>
    public List<int> RowsOfWrongLength()
    {
        var wrong = new List<int>();
        for (int row = 1; row < rows.Length; row++)
        {
            if (rows[row].Length != rows[0].Length)
            {
                wrong.Add(row);
            }
        }
        return wrong;
    }

    /// <summary>
    /// The cell: every tile that can be reached from the mattress without passing a door, a wall or the stones (a flood fill).
    /// The cell's floor is the same '.' as the corridors' floor, so this is how the two are told apart.
    /// </summary>
    public HashSet<Vector2Int> CellTiles()
    {
        var cell = new HashSet<Vector2Int>();
        List<Vector2Int> mattress = FindAll(Mattress);
        if (mattress.Count == 0)
        {
            return cell;
        }
        var waiting = new Stack<Vector2Int>();
        waiting.Push(mattress[0]);
        while (waiting.Count > 0)
        {
            Vector2Int tile = waiting.Pop();
            if (cell.Contains(tile) || IsWall(tile) || IsDoor(tile.x, tile.y) || SymbolAt(tile) == Stones)
            {
                continue;
            }
            cell.Add(tile);
            foreach (Vector2Int side in Sides)
            {
                waiting.Push(tile + side);
            }
        }
        return cell;
    }

    /// <summary>
    /// The number of steps from a start tile to every tile that can be reached through the tiles the test lets through
    /// (a breadth-first search). The start is 0 steps away. Tiles that can't be reached are not in the result.
    /// </summary>
    public Dictionary<Vector2Int, int> StepsFrom(Vector2Int start, System.Func<Vector2Int, bool> canPass)
    {
        var steps = new Dictionary<Vector2Int, int> { [start] = 0 };
        var waiting = new Queue<Vector2Int>();
        waiting.Enqueue(start);
        while (waiting.Count > 0)
        {
            Vector2Int tile = waiting.Dequeue();
            foreach (Vector2Int side in Sides)
            {
                Vector2Int next = tile + side;
                if (!steps.ContainsKey(next) && canPass(next))
                {
                    steps[next] = steps[tile] + 1;
                    waiting.Enqueue(next);
                }
            }
        }
        return steps;
    }

    /// <summary>
    /// The tiles on a straight line from one tile to another, both included, if the line is along a row or a column
    /// and every tile on it can be walked on. Otherwise null: a guard can't walk that line, because he would go through rock.
    /// </summary>
    public List<Vector2Int> StraightWalk(Vector2Int from, Vector2Int to)
    {
        if (from.x != to.x && from.y != to.y)
        {
            return null;
        }
        Vector2Int step = new Vector2Int(System.Math.Sign(to.x - from.x), System.Math.Sign(to.y - from.y));
        var tiles = new List<Vector2Int> { from };
        for (Vector2Int tile = from; tile != to;)
        {
            tile += step;
            tiles.Add(tile);
        }
        foreach (Vector2Int tile in tiles)
        {
            if (!IsWalkable(tile))
            {
                return null;
            }
        }
        return tiles;
    }
}
