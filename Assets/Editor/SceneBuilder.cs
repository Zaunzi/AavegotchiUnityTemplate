#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SceneBuilder
{
    static Material _trunk;
    static Material _leaves;
    static Material _stone;

    [MenuItem("Tools/Build Trees and Castle")]
    public static void Build()
    {
        _trunk  = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/TreeTrunk.mat");
        _leaves = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/TreeLeaves.mat");
        _stone  = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/CastleStone.mat");

        BuildTrees();
        BuildCastle();

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("SceneBuilder: trees and castle placed.");
    }

    // ---------------------------------------------------------------
    // TREES
    // ---------------------------------------------------------------
    static void BuildTrees()
    {
        var parent = GameObject.Find("Trees");
        if (parent == null) parent = new GameObject("Trees");

        Vector3[] spots =
        {
            new(-15, 0,  10), new(-10, 0,  20), new( -5, 0,  15),
            new( 12, 0,   8), new( 18, 0,  22), new( 25, 0,   5),
            new(-20, 0, -12), new( -8, 0, -18), new(  5, 0, -10),
            new( 20, 0, -15), new(-25, 0,  30), new( 15, 0, -25),
        };

        foreach (var pos in spots)
            PlaceTree(parent.transform, pos);
    }

    static void PlaceTree(Transform parent, Vector3 worldPos)
    {
        var root = new GameObject("Tree");
        root.transform.SetParent(parent, false);
        root.transform.position = worldPos;
        root.isStatic = true;

        // Trunk
        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(root.transform, false);
        trunk.transform.localPosition = new Vector3(0, 1.5f, 0);
        trunk.transform.localScale    = new Vector3(0.4f, 1.5f, 0.4f);
        trunk.isStatic = true;
        SetMat(trunk, _trunk);

        // Canopy
        var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        canopy.name = "Canopy";
        canopy.transform.SetParent(root.transform, false);
        canopy.transform.localPosition = new Vector3(0, 4.5f, 0);
        canopy.transform.localScale    = new Vector3(3f, 3f, 3f);
        canopy.isStatic = true;
        SetMat(canopy, _leaves);
    }

    // ---------------------------------------------------------------
    // CASTLE  (centred at world 40, 0, 40)
    // ---------------------------------------------------------------
    static void BuildCastle()
    {
        var castleGO = GameObject.Find("Castle");
        if (castleGO == null)
        {
            castleGO = new GameObject("Castle");
            castleGO.transform.position = new Vector3(40, 0, 40);
        }
        var p = castleGO.transform;

        const float cx    = 40f;
        const float cz    = 40f;
        const float halfW = 14f;
        const float wallH = 6f;
        const float wallT = 1.5f;

        // Curtain walls
        MakeBox(p, "Wall_N",   new Vector3(cx,       wallH/2f, cz+halfW), new Vector3(halfW*2-2f, wallH, wallT));
        MakeBox(p, "Wall_S_L", new Vector3(cx-7f,    wallH/2f, cz-halfW), new Vector3(halfW-3f,   wallH, wallT));
        MakeBox(p, "Wall_S_R", new Vector3(cx+7f,    wallH/2f, cz-halfW), new Vector3(halfW-3f,   wallH, wallT));
        MakeBox(p, "Gate_Top", new Vector3(cx,        wallH-1f, cz-halfW), new Vector3(6f,         2f,    wallT));
        MakeBox(p, "Wall_E",   new Vector3(cx+halfW, wallH/2f, cz),       new Vector3(wallT, wallH, halfW*2-2f));
        MakeBox(p, "Wall_W",   new Vector3(cx-halfW, wallH/2f, cz),       new Vector3(wallT, wallH, halfW*2-2f));

        // Battlements
        AddMerlons(p, cx, cz, halfW, wallH, wallT);

        // Corner towers
        PlaceTower(p, "Tower_NE", new Vector3(cx+halfW, 0, cz+halfW), 3f, 10f);
        PlaceTower(p, "Tower_NW", new Vector3(cx-halfW, 0, cz+halfW), 3f, 10f);
        PlaceTower(p, "Tower_SE", new Vector3(cx+halfW, 0, cz-halfW), 3f, 10f);
        PlaceTower(p, "Tower_SW", new Vector3(cx-halfW, 0, cz-halfW), 3f, 10f);

        // Central keep
        PlaceTower(p, "Keep", new Vector3(cx, 0, cz+4f), 5f, 16f);
    }

    static void PlaceTower(Transform parent, string tName, Vector3 pos, float radius, float height)
    {
        var tower = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tower.name = tName;
        tower.transform.SetParent(parent, false);
        tower.transform.position   = pos + Vector3.up * (height / 2f);
        tower.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
        tower.isStatic = true;
        SetMat(tower, _stone);

        var cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cap.name = tName + "_Cap";
        cap.transform.SetParent(parent, false);
        cap.transform.position   = pos + Vector3.up * (height + 0.75f);
        cap.transform.localScale = new Vector3(radius * 2.3f, 0.75f, radius * 2.3f);
        cap.isStatic = true;
        SetMat(cap, _stone);
    }

    static void MakeBox(Transform parent, string bName, Vector3 worldPos, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = bName;
        go.transform.SetParent(parent, false);
        go.transform.position   = worldPos;
        go.transform.localScale = size;
        go.isStatic = true;
        SetMat(go, _stone);
    }

    static void AddMerlons(Transform parent, float cx, float cz, float halfW, float wallH, float wallT)
    {
        float merW = 1.2f, merH = 1.2f, merD = wallT + 0.2f;
        float top = wallH + merH / 2f;

        for (int i = -5; i <= 5; i++)
        {
            if (i == 0) continue;
            MakeBox(parent, $"Mer_N_{i}", new Vector3(cx + i * 2.2f, top, cz + halfW), new Vector3(merW, merH, merD));
            if (Mathf.Abs(i) > 1)
                MakeBox(parent, $"Mer_S_{i}", new Vector3(cx + i * 2.2f, top, cz - halfW), new Vector3(merW, merH, merD));
            MakeBox(parent, $"Mer_E_{i}", new Vector3(cx + halfW, top, cz + i * 2.2f), new Vector3(merD, merH, merW));
            MakeBox(parent, $"Mer_W_{i}", new Vector3(cx - halfW, top, cz + i * 2.2f), new Vector3(merD, merH, merW));
        }
    }

    static void SetMat(GameObject go, Material mat)
    {
        if (mat == null) return;
        var r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }
}
#endif
