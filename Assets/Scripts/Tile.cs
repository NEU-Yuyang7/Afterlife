using UnityEngine;

public enum TileBaseColor { White, Black }
public enum TileVariant { Normal, Goal } // White2/Black2 = Goal

public class Tile : MonoBehaviour
{
    public bool IsGoal => variant == TileVariant.Goal;

    [Header("Tile Identity")]
    public TileBaseColor baseColor = TileBaseColor.White;
    public TileVariant variant = TileVariant.Normal;

    [Tooltip("Goal tile usually should not change color. Keep it true for White2/Black2.")]
    public bool lockColor = false;

    [Header("Materials")]
    public Material white1;
    public Material white2;
    public Material black1;
    public Material black2;

    [Header("Auto")]
    public Vector2Int grid; // (-2..2, -2..2)

    Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        grid = WorldToGrid(transform.position);
        ApplyMaterial();
    }

    public static Vector2Int WorldToGrid(Vector3 world)
    {
        // 你的地块 y=0，坐标都是整数：(-2..2)
        int x = Mathf.RoundToInt(world.x);
        int z = Mathf.RoundToInt(world.z);
        return new Vector2Int(x, z);
    }

    public static Vector3 GridToWorld(Vector2Int grid, float y)
    {
        return new Vector3(grid.x, y, grid.y);
    }

    public bool IsColor(TileBaseColor c) => baseColor == c;

    public void SetColor(TileBaseColor c)
    {
        if (lockColor) return; // 目标点默认不允许变色（推荐）
        baseColor = c;
        ApplyMaterial();
    }

    public void ForceSetColor(TileBaseColor c)
    {
        // 如果你以后想让 goal 也能变色，用这个
        baseColor = c;
        ApplyMaterial();
    }

    public void ApplyMaterial()
    {
        if (!rend) rend = GetComponent<Renderer>();
        if (!rend) return;

        if (baseColor == TileBaseColor.White)
            rend.sharedMaterial = (variant == TileVariant.Goal) ? white2 : white1;
        else
            rend.sharedMaterial = (variant == TileVariant.Goal) ? black2 : black1;
    }
}
