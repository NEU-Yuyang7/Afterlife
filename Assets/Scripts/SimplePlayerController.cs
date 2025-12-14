using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public enum PlayerType { White, Black }

public class PlayerController : MonoBehaviour
{
    public PlayerType playerType;
    public float moveStep = 1f;
    public float moveSpeed = 6f;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip footstepClip;

    [Header("Grid Bounds")]
    public int minX = -2, maxX = 2;
    public int minZ = -2, maxZ = 2;

    [Header("World Y")]
    public float playerY = 0.5f;

    private bool isMoving = false;

    // === 让玩家能互相找到对方（不用 Physics）===
    private static readonly Dictionary<Vector2Int, PlayerController> occ = new();

    void OnEnable()
    {
        RegisterAt(CurrentGrid());
    }
    void OnDisable()
    {
        UnregisterAt(CurrentGrid());
    }

    void Awake()
    {
        if (!sfxSource)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f; // 2D
        }
    }

    void Update()
    {
        if (isMoving) return;

        Vector3 dir = GetInputDirection();
        if (dir != Vector3.zero)
        {
            TryMove(dir);
        }
    }

    Vector3 GetInputDirection()
    {
        if (playerType == PlayerType.White)
        {
            if (Input.GetKeyDown(KeyCode.W)) return Vector3.forward;
            if (Input.GetKeyDown(KeyCode.S)) return Vector3.back;
            if (Input.GetKeyDown(KeyCode.A)) return Vector3.left;
            if (Input.GetKeyDown(KeyCode.D)) return Vector3.right;
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.UpArrow)) return Vector3.forward;
            if (Input.GetKeyDown(KeyCode.DownArrow)) return Vector3.back;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) return Vector3.left;
            if (Input.GetKeyDown(KeyCode.RightArrow)) return Vector3.right;
        }
        return Vector3.zero;
    }

    void FaceDirection(Vector3 dir)
    {
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }

    // === 核心移动逻辑 ===
    void TryMove(Vector3 dir)
    {
        FaceDirection(dir);

        Vector2Int A = CurrentGrid();
        Vector2Int step = DirToStep(dir);
        Vector2Int B = A + step;       // 下一格
        Vector2Int C = A + step * 2;   // 再下一格

        // 0) 边界：B 必须在 5*5 范围内，否则不能动
        if (!InBounds(B)) return;

        Tile tileA = GetTileAt(A);
        Tile tileB = GetTileAt(B);
        if (tileA == null || tileB == null) return;

        TileBaseColor myColor = (playerType == PlayerType.White) ? TileBaseColor.White : TileBaseColor.Black;

        // 1) 正常走：B 是自己颜色且无人
        if (tileB.IsColor(myColor) && !HasPlayerAt(B))
        {
            StartCoroutine(MovePlayerTo(B));
            return;
        }

        // 2/3) 交换条件：B 颜色 != 自己 且 C 在边界且 C 颜色 == 自己
        if (!InBounds(C)) return;
        Tile tileC = GetTileAt(C);
        if (tileC == null) return;

        bool patternMatch = (!tileB.IsColor(myColor)) && tileC.IsColor(myColor);
        if (!patternMatch) return;

        // 2) 下一格没人：交换(B,C)颜色后，自己移动到 B
        if (!HasPlayerAt(B))
        {
            SwapTileColors(tileB, tileC);
            StartCoroutine(MovePlayerTo(B));
            return;
        }

        // 3) 下一格有人：交换后，两个玩家都前进一格（B->C 的人往 C）
        PlayerController other = GetPlayerAt(B);
        if (other == null) return;

        // C 不能再有人（否则就卡死）
        if (HasPlayerAt(C)) return;

        // 交换颜色
        SwapTileColors(tileB, tileC);

        // 两人同时移动：我 A->B，对方 B->C
        StartCoroutine(MoveTwoPlayers(A, B, other, C));
    }

    // === Tile 交换：只交换“颜色”，Goal 点默认 lockColor=true 就不会变 ===
    void SwapTileColors(Tile tileB, Tile tileC)
    {
        // 如果你希望 goal 也参与交换，把 SetColor 换成 ForceSetColor
        TileBaseColor b = tileB.baseColor;
        TileBaseColor c = tileC.baseColor;

        tileB.SetColor(c);
        tileC.SetColor(b);

        // 保险：如果 tile lockColor 导致没交换成功，你可能想阻止移动
        // 这里先不阻止（按你需求更偏“规则优先”），如需严格可加判断。
    }

    // === 协程移动 ===
    IEnumerator MovePlayerTo(Vector2Int to)
    {
        if (footstepClip) sfxSource.PlayOneShot(footstepClip);

        isMoving = true;

        Vector2Int from = CurrentGrid();
        UnregisterAt(from);
        RegisterAt(to);

        Vector3 start = transform.position;
        Vector3 end = Tile.GridToWorld(to, playerY);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }
        transform.position = end;

        isMoving = false;
    }

    IEnumerator MoveTwoPlayers(Vector2Int myFrom, Vector2Int myTo, PlayerController other, Vector2Int otherTo)
    {
        if (footstepClip) sfxSource.PlayOneShot(footstepClip);
        if (other.footstepClip) other.sfxSource.PlayOneShot(other.footstepClip);

        // 锁定双方输入
        isMoving = true;
        other.isMoving = true;

        // 更新占用表（先改占用，避免中途再被判定）
        UnregisterAt(myFrom);
        other.UnregisterAt(myTo); // other 当前在 B=myTo
        RegisterAt(myTo);
        other.RegisterAt(otherTo);

        Vector3 myStart = transform.position;
        Vector3 myEnd = Tile.GridToWorld(myTo, playerY);

        Vector3 otherStart = other.transform.position;
        Vector3 otherEnd = Tile.GridToWorld(otherTo, other.playerY);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(myStart, myEnd, t);
            other.transform.position = Vector3.Lerp(otherStart, otherEnd, t);
            yield return null;
        }

        transform.position = myEnd;
        other.transform.position = otherEnd;

        isMoving = false;
        other.isMoving = false;
    }

    // === 工具函数 ===
    Vector2Int CurrentGrid()
    {
        int x = Mathf.RoundToInt(transform.position.x);
        int z = Mathf.RoundToInt(transform.position.z);
        return new Vector2Int(x, z);
    }

    Vector2Int DirToStep(Vector3 dir)
    {
        // 你的移动只会是四向，moveStep=1
        if (dir == Vector3.forward) return new Vector2Int(0, 1);
        if (dir == Vector3.back) return new Vector2Int(0, -1);
        if (dir == Vector3.left) return new Vector2Int(-1, 0);
        if (dir == Vector3.right) return new Vector2Int(1, 0);
        return Vector2Int.zero;
    }

    bool InBounds(Vector2Int g)
    {
        return g.x >= minX && g.x <= maxX && g.y >= minZ && g.y <= maxZ;
    }

    Tile GetTileAt(Vector2Int g)
    {
        // 简单稳定：用 Physics Overlap 找 Tile（地块 Plane 必须有 Collider）
        Vector3 world = Tile.GridToWorld(g, 0f);
        Collider[] hits = Physics.OverlapSphere(world + Vector3.up * 0.05f, 0.2f);

        foreach (var h in hits)
        {
            Tile t = h.GetComponent<Tile>();
            if (t != null) return t;
        }
        return null;
    }

    // === Occupancy ===
    void RegisterAt(Vector2Int g) => occ[g] = this;
    void UnregisterAt(Vector2Int g)
    {
        if (occ.TryGetValue(g, out var p) && p == this)
            occ.Remove(g);
    }

    bool HasPlayerAt(Vector2Int g) => occ.ContainsKey(g);

    PlayerController GetPlayerAt(Vector2Int g)
    {
        occ.TryGetValue(g, out var p);
        return p;
    }

    public Vector2Int GetCurrentGrid()
    {
        int x = Mathf.RoundToInt(transform.position.x);
        int z = Mathf.RoundToInt(transform.position.z);
        return new Vector2Int(x, z);
    }
}
