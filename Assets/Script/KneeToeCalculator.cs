using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KneeToeCalculator : MonoBehaviour
{
    [Header("関節のTransform設定")]
    [Tooltip("膝の関節オブジェクト")]
    public Transform kneeJoint;
    [Tooltip("足首の関節オブジェクト（中心基準）")]
    public Transform ankleJoint;
    [Tooltip("つま先の関節オブジェクト")]
    public Transform toeJoint;

    [Header("UIとカメラの設定")]
    [Tooltip("ズレ角度を表示するTextMeshProのUI要素")]
    public TextMeshProUGUI alignmentDisplayText;
    [Tooltip("追従させるCanvasのRectTransform")]
    public RectTransform alignmentCanvasRect;
    [Tooltip("XR Origin内のMain Camera")]
    public Camera xrCamera;
    [Tooltip("足首関節からのUIの相対的な位置")]
    public Vector3 positionOffset = new Vector3(0.2f, 0.2f, 0);

    [Header("扇形の可視化設定")]
    [Tooltip("扇形メッシュを表示するゲームオブジェクト")]
    public GameObject alignmentVisualizerObject;
    [Tooltip("扇形の半径")]
    public float arcRadius = 0.2f;
    [Tooltip("扇形の解像度")]
    [Range(2, 50)]
    public int arcResolution = 20;

    [Header("扇形の色設定")]
    [Tooltip("アライメントが良い（0度に近い）時の色")]
    public Color goodAlignmentColor = new Color(0, 1, 0, 0.5f); // 半透明の緑
    [Tooltip("アライメントが悪い（ズレている）時の色")]
    public Color badAlignmentColor = new Color(1, 0, 0, 0.5f); // 半透明の赤
    [Tooltip("この角度以上ズレたら完全に「悪い色」になる")]
    public float badAlignmentAngleThreshold = 15.0f; // 15度

    // --- Private variables ---
    private float alignmentAngle; // 左右のズレ角度（Signed）
    private Mesh alignmentMesh;
    private MeshRenderer visualizerRenderer;

    void Start()
    {
        if (xrCamera == null)
        {
            UnityEngine.Debug.LogError("XR Cameraが設定されていません。");
        }

        // 扇形オブジェクトのコンポーネントを取得
        if (alignmentVisualizerObject != null)
        {
            MeshFilter meshFilter = alignmentVisualizerObject.GetComponent<MeshFilter>();
            visualizerRenderer = alignmentVisualizerObject.GetComponent<MeshRenderer>();

            if (meshFilter == null || visualizerRenderer == null)
            {
                UnityEngine.Debug.LogError("Alignment Visualizer ObjectにMeshFilterとMeshRendererが必要です。");
                alignmentVisualizerObject = null;
            }
            else
            {
                alignmentMesh = new Mesh();
                alignmentMesh.name = "Alignment Arc Mesh";
                meshFilter.mesh = alignmentMesh;
            }
        }
    }

    void LateUpdate()
    {
        if (kneeJoint == null || ankleJoint == null || toeJoint == null)
        {
            return;
        }

        // --- ズレ角度の計算 ---
        // 1. 足首から膝へのベクトル (修正)
        Vector3 vecAnkleToKnee = kneeJoint.position - ankleJoint.position;
        // 2. 足首からつま先へのベクトル
        Vector3 vecAnkleToToe = toeJoint.position - ankleJoint.position;

        // 3. 両方のベクトルを地面（XZ平面）に投影する
        //    Vector3.up（ワールドの上）を法線とする平面に投影
        Vector3 vecKneeProjected = Vector3.ProjectOnPlane(vecAnkleToKnee, Vector3.up);
        Vector3 vecToeProjected = Vector3.ProjectOnPlane(vecAnkleToToe, Vector3.up);

        // 4. 投影した2つのベクトル間の「符号付き角度」を計算する
        //    Y軸を回転軸として、足首→膝ベクトルから見て、足首→つま先ベクトルが右にあるか(+)左にあるか(-)を計算
        alignmentAngle = Vector3.SignedAngle(vecKneeProjected, vecToeProjected, Vector3.up);

        // --- UIの更新 ---
        if (alignmentDisplayText != null)
        {
            // F1: 小数点以下1桁。Mathf.Absで絶対値を表示
            alignmentDisplayText.text = Mathf.Abs(alignmentAngle).ToString("F0") + "°";
        }
        UpdateCanvasTransform(vecKneeProjected);

        // --- 扇形の更新 ---
        if (alignmentVisualizerObject != null)
        {
            UpdateVisualizerTransform();
            GenerateArcMesh(vecKneeProjected, vecToeProjected); // 2つのベクトルを渡す
            UpdateVisualizerColor();
        }
    }

    // UI (Canvas) の位置と向きを更新
    void UpdateCanvasTransform(Vector3 kneeProjectedVec)
    {
        if (alignmentCanvasRect == null || xrCamera == null) return;

        // 足首の「前方」「側方」の方向を定義する
        Vector3 forwardDir = kneeProjectedVec.normalized;
        Vector3 sideDir = Vector3.Cross(Vector3.up, forwardDir).normalized; // Y軸と前方の外積で側方ベクトルを計算

        Vector3 upDir = Vector3.up;

        // Inspectorで設定されたpositionOffsetを各方向へのオフセットとして適用
        Vector3 totalOffset = (sideDir * positionOffset.x) + (upDir * positionOffset.y) + (forwardDir * positionOffset.z);

        alignmentCanvasRect.position = ankleJoint.position + totalOffset;
        alignmentCanvasRect.rotation = Quaternion.LookRotation(alignmentCanvasRect.position - xrCamera.transform.position);
    }

    // 扇形オブジェクトの位置と向きを更新
    void UpdateVisualizerTransform()
    {
        // 扇形は足首の位置に配置
        alignmentVisualizerObject.transform.position = ankleJoint.position;
        // 回転をリセットし、ワールド座標のXZ平面がローカル座標のXZ平面と一致するようにする
        alignmentVisualizerObject.transform.rotation = Quaternion.identity;
    }

    // 扇形のメッシュを生成・更新
    void GenerateArcMesh(Vector3 kneeProjectedVec, Vector3 toeProjectedVec)
    {
        alignmentMesh.Clear();

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        // 扇の中心点 (足首の位置)
        vertices.Add(Vector3.zero);

        // 扇の終了方向（足首からつま先への投影ベクトル）
        Vector3 endDirection = kneeProjectedVec.normalized * arcRadius;
        // 扇の開始方向（膝から足首への投影ベクトル）
        Vector3 startDirection = toeProjectedVec.normalized * arcRadius;

        // ベクトルが0だとSlerpが失敗するので、最小限のベクトルを保証する
        if (startDirection.sqrMagnitude < 0.001f) startDirection = Vector3.forward * arcRadius;
        if (endDirection.sqrMagnitude < 0.001f) endDirection = Vector3.forward * arcRadius;

        // 開始点
        vertices.Add(startDirection);

        // 円弧上の頂点を計算 (Slerpで補間)
        for (int i = 1; i <= arcResolution; i++)
        {
            float t = (float)i / arcResolution;
            // Vector3.Slerp(開始, 終了, 割合) で2ベクトル間を球形補間
            Vector3 point = Vector3.Slerp(startDirection, endDirection, t);
            vertices.Add(point);
        }

        // 三角形を定義
        for (int i = 1; i < vertices.Count - 1; i++)
        {
            triangles.Add(0);       // 中心

            // alignmentAngleの符号で頂点順を決定し、常に表を向くようにする
            if (alignmentAngle >= 0)
            {
                triangles.Add(i + 1);
                triangles.Add(i);
            }
            else
            {
                triangles.Add(i);
                triangles.Add(i + 1);
            }
        }

        alignmentMesh.vertices = vertices.ToArray();
        alignmentMesh.triangles = triangles.ToArray();
        alignmentMesh.RecalculateNormals(); // 法線を再計算して正しく描画されるようにする
    }

    // 扇形の色を角度に応じて更新
    void UpdateVisualizerColor()
    {
        // 角度の絶対値（ズレの大きさ）に基づいて0-1の割合を計算
        float t = Mathf.InverseLerp(0, badAlignmentAngleThreshold, Mathf.Abs(alignmentAngle));
        Color newColor = Color.Lerp(goodAlignmentColor, badAlignmentColor, t);

        if (visualizerRenderer != null)
        {
            visualizerRenderer.material.color = newColor;
        }
    }
}
