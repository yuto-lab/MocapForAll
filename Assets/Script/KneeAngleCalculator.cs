using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class KneeAngleCalculator : MonoBehaviour
{
    [Header("関節のTransform設定")]
    [Tooltip("腰の関節オブジェクトをここに設定")]
    public Transform hipJoint;
    [Tooltip("膝の関節オブジェクトをここに設定")]
    public Transform kneeJoint;
    [Tooltip("足首の関節オブジェクトをここに設定")]
    public Transform ankleJoint;

    [Header("UIとカメラの設定")]
    [Tooltip("角度を表示するTextMeshProのUI要素")]
    public TextMeshProUGUI angleDisplayText;
    [Tooltip("追従させるCanvasのRectTransformを設定")]
    public RectTransform angleCanvasRect;
    [Tooltip("XR Origin内のMain Cameraを設定")]
    public Camera xrCamera;
    [Tooltip("膝関節からのUIの相対的な位置")]
    public Vector3 positionOffset = new Vector3(0, 0.3f, 0);

    [Header("扇形の可視化設定 (Angle Visualizer Settings)")]
    [Tooltip("扇形メッシュを表示するゲームオブジェクト")]
    public GameObject angleVisualizerObject;
    [Tooltip("扇形の半径")]
    public float arcRadius = 0.2f;
    [Tooltip("扇形の解像度（高いほど滑らか）")]
    [Range(2, 50)]
    public int arcResolution = 20;

    [Header("扇形の色設定")]
    [Tooltip("角度が良い（大きい）時の色")]
    public Color goodAngleColor = new Color(0, 1, 0, 0.5f); // 半透明の緑
    [Tooltip("角度が悪い（小さい）時の色")]
    public Color badAngleColor = new Color(1, 0, 0, 0.5f); // 半透明の赤
    [Tooltip("この角度以下で完全に「悪い色」になる")]
    public float badAngleThreshold = 90f;
    [Tooltip("この角度以上で完全に「良い色」になる")]
    public float goodAngleThreshold = 160f;

    // --- Private variables ---
    private float kneeAngle;
    private Mesh angleMesh;
    private MeshRenderer visualizerRenderer;

    void Start()
    {
        if (xrCamera == null)
        {
            UnityEngine.Debug.LogError("XR Cameraが設定されていません。");
        }

        // 扇形オブジェクトのコンポーネントを取得
        if (angleVisualizerObject != null)
        {
            MeshFilter meshFilter = angleVisualizerObject.GetComponent<MeshFilter>();
            visualizerRenderer = angleVisualizerObject.GetComponent<MeshRenderer>();

            if (meshFilter == null || visualizerRenderer == null)
            {
                UnityEngine.Debug.LogError("Angle Visualizer ObjectにMeshFilterとMeshRendererが必要です。");
                angleVisualizerObject = null; // エラーがあったら無効化
            }
            else
            {
                angleMesh = new Mesh();
                angleMesh.name = "Angle Arc Mesh";
                meshFilter.mesh = angleMesh;
            }
        }
    }

    void LateUpdate()
    {
        // --- 必須オブジェクトのチェック ---
        if (hipJoint == null || kneeJoint == null || ankleJoint == null)
        {
            return;
        }

        // --- 角度計算 ---
        Vector3 thighVector = hipJoint.position - kneeJoint.position;
        Vector3 calfVector = ankleJoint.position - kneeJoint.position;
        kneeAngle = Vector3.Angle(thighVector, calfVector);

        // --- UIの更新 ---
        if (angleDisplayText != null)
        {
            angleDisplayText.text = kneeAngle.ToString("F0") + "°";
        }
        UpdateCanvasTransform();

        // --- 扇形の更新 ---
        if (angleVisualizerObject != null)
        {
            UpdateVisualizerTransform(thighVector, calfVector);
            GenerateArcMesh(); // 引数をなくし、クラス変数のkneeAngleを使用するように変更
            UpdateVisualizerColor();
        }
    }

    // UI (Canvas) の位置と向きを更新
    void UpdateCanvasTransform()
    {
        if (angleCanvasRect == null || xrCamera == null) return;
        angleCanvasRect.position = kneeJoint.position + positionOffset;
        angleCanvasRect.rotation = Quaternion.LookRotation(angleCanvasRect.position - xrCamera.transform.position);
    }

    // 扇形オブジェクトの位置と向きを更新
    void UpdateVisualizerTransform(Vector3 thighVec, Vector3 calfVec)
    {
        angleVisualizerObject.transform.position = kneeJoint.position;

        // 2つのベクトルの外積で、扇形が乗る平面の法線ベクトルを求める
        Vector3 normal = Vector3.Cross(thighVec, calfVec);

        // ベクトルが一直線に並ぶなどで外積が0になる場合のエラーを回避
        if (normal.sqrMagnitude > 0.001f)
        {
            // 腿のベクトル(thighVec)をオブジェクトのZ軸（前方）、法線ベクトル(normal)をY軸（上方）として回転を定義
            angleVisualizerObject.transform.rotation = Quaternion.LookRotation(thighVec, normal);
        }
    }

    // 扇形のメッシュを生成・更新
    void GenerateArcMesh()
    {
        angleMesh.Clear();

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        // 扇の中心点
        vertices.Add(Vector3.zero);

        // 扇の開始方向は腿のベクトルに沿う。
        // UpdateVisualizerTransformで設定されたローカル空間では、これはVector3.forwardに相当する。
        Vector3 startDirection = Vector3.forward;

        // 円弧上の頂点を計算
        for (int i = 0; i <= arcResolution; i++)
        {
            float currentAngle = (float)i / arcResolution * kneeAngle;

            // Y軸（平面の法線ベクトルに相当）を中心に開始方向を回転させ、円弧上の点を生成する
            Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
            Vector3 point = rotation * startDirection * arcRadius;
            vertices.Add(point);
        }

        // 三角形を定義 (表面が正しく向くように頂点順を調整)
        for (int i = 0; i < arcResolution; i++)
        {
            triangles.Add(0);       // 中心
            triangles.Add(i + 1);
            triangles.Add(i + 2);
        }

        angleMesh.vertices = vertices.ToArray();
        angleMesh.triangles = triangles.ToArray();
        angleMesh.RecalculateNormals();
    }

    // 扇形の色を角度に応じて更新
    void UpdateVisualizerColor()
    {
        // 0-1の割合を計算 (0=悪い角度, 1=良い角度)
        float t = Mathf.InverseLerp(badAngleThreshold, goodAngleThreshold, kneeAngle);
        Color newColor = Color.Lerp(badAngleColor, goodAngleColor, t);

        if (visualizerRenderer != null)
        {
            visualizerRenderer.material.color = newColor;
        }
    }
}

