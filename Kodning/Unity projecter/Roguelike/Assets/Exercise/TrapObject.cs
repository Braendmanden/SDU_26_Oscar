using UnityEngine;
using UnityEngine.Tilemaps;


public class TrapObject : CellObject
{
    /// This is our new CellObject, we want it to be:
    /// - passable
    /// - when we move onto it we get some damage (lose some food)
    /// - destroy it after applying damage
    /// We could either use a tile for visuals (like with the WallObject) or a sprite (like the FoodObject); it's up to you. In the solution I will use a tile.
    /// 
    /// Stuff to do:
    /// - In TrapObject:
    ///   - do we need any variables for our trap?
    ///   - do we need to override any of the virtual methods in CellObject?
    ///     - how do we implement the trap functionality?
    /// - In the editor:
    ///   - make a prefab for the trap gameobject
    /// - In BoardManager:
    ///   - add a TrapObject variable in BoardManager to store the prefab
    ///   - use GenerateCellObject to create traps 
    /// 

    public Tile ObstacleTile;
    private Tile m_OriginalTile;

    public int damage = 10;

    public override void Init(Vector2Int cell)
    {
        base.Init(cell);

        m_OriginalTile = GameManager.Instance.BoardManager.GetCellTile(cell);
        GameManager.Instance.BoardManager.SetCellTile(cell, ObstacleTile);
    }

    public override bool PlayerWantsToEnter()
    {
        GameManager.Instance.ChangeFood(-damage);

        GameManager.Instance.BoardManager.SetCellTile(m_Cell, m_OriginalTile);
        Destroy(gameObject);
        return true;
    }
}
