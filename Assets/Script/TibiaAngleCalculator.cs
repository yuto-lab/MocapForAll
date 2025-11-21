using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class TibiaAngleCalculator : MonoBehaviour
{
    // 体幹角度計算用のジョイント (中点計算に使用)
    public Transform leftAnkleJoint; // 左腰
    public Transform rightAnkleJoint; // 右腰
    public Transform leftKneeJoint; // 左肩
    public Transform rightKneeJoint; // 右肩

    // UI表示用 (Unity Editorで割り当てる)
    public TextMeshProUGUI angleTextUI; // TextMeshProUGUIが必要です

    // **【修正点】Line Rendererのベースマテリアルをアセットから参照するためのフィールド**
    // Unity EditorのInspectorで、参照したいアセット（例: MAT_Blue）をここにドラッグ＆ドロップしてください。
    public Material baseLineMaterial;

    // 【修正点】外部スクリプト（TrunkTibiaDifferenceCalculator）が参照するための公開された角度値
    public float currentAngle { get; private set; } = float.NaN; // private set で外部からの変更を防ぐ

    // 体幹軸描画用のLine Renderer
    private LineRenderer tibiaAxisLine;

    // **変更点: 実行時に複製されたマテリアルインスタンスへの参照を保持**
    private Material tibiaLineMaterial;

    void Start()
    {
        // --- 1. Line Rendererの動的生成 ---
        tibiaAxisLine = gameObject.AddComponent<LineRenderer>();
        tibiaAxisLine.positionCount = 2; // 2点（腰中点と肩中点）のみ

        // --- 2. マテリアルの参照と設定 ---
        if (baseLineMaterial != null)
        {
            // **修正ロジック:** 外部から割り当てられたマテリアルを複製（インスタンス化）して使用します。
            // これにより、Line RendererのstartColor/endColorが反映され、同時に
            // オリジナルのアセットが実行時に変更されるのを防ぎます。
            tibiaLineMaterial = new Material(baseLineMaterial);
            tibiaAxisLine.material = tibiaLineMaterial;
        }
        else
        {
            // 割り当てがない場合のフォールバック
            Debug.LogError("Base Line Material (MAT_Blue Asset) is not assigned in the Inspector! Using fallback Unlit/Color material.");
            tibiaLineMaterial = new Material(Shader.Find("Unlit/Color"));
            tibiaAxisLine.material = tibiaLineMaterial;
        }

        // --- 3. ラインの見た目設定 (強調表示) ---
        tibiaAxisLine.startWidth = 0.05f;
        tibiaAxisLine.endWidth = 0.05f;

        // 通常時の初期色を設定 (青)
        Color baseColor = Color.blue;
        baseColor.a = 1.0f; // 不透明にする

        // Line RendererのColorプロパティに設定
        tibiaAxisLine.startColor = baseColor;
        tibiaAxisLine.endColor = baseColor;
    }

    void Update()
    {
        CalculateAndVisualizetibiaAngle();
    }

    void CalculateAndVisualizetibiaAngle()
    {
        // ジョイントがすべて割り当てられているかチェック
        if (leftAnkleJoint == null || rightAnkleJoint == null ||
            leftKneeJoint == null || rightKneeJoint == null)
        {
            if (angleTextUI != null)
            {
                angleTextUI.text = "ジョイント未割り当て";
            }
            tibiaAxisLine.enabled = false;
            return;
        }
        tibiaAxisLine.enabled = true;

        // --- 1. 両腰の中点 (Ankle Center) を計算 ---
        Vector3 AnklePos = (leftAnkleJoint.position + rightAnkleJoint.position) / 2f;

        // --- 2. 両肩の中点 (Knee Center) を計算 ---
        Vector3 KneePos = (leftKneeJoint.position + rightKneeJoint.position) / 2f;

        // 3. 体幹ベクトルの定義
        Vector3 torsoVector = KneePos - AnklePos;

        // 4. 体幹軸ラインの描画 (強調表示)
        tibiaAxisLine.SetPosition(0, AnklePos);
        tibiaAxisLine.SetPosition(1, KneePos);

        // --- 5. 垂直軸 (Y軸) との角度を計算 (3D空間全体で判定) ---
        float angleToVertical = Vector3.Angle(torsoVector, Vector3.up);

        // 【修正点】計算結果を公開プロパティに格納
        currentAngle = angleToVertical;

        // 角度の表示と色による警告
        if (angleTextUI != null)
        {
            angleTextUI.text = $"脛角度: {angleToVertical:F1}°";

            Color targetColor;

            if (angleToVertical > 45f) // 45度を超えたら警告
            {
                angleTextUI.color = Color.red;
                targetColor = Color.red;
            }
            else
            {
                angleTextUI.color = Color.white;
                targetColor = Color.blue; // 通常色
            }

            // Alpha値を1.0に強制設定し、Line RendererのColorプロパティ経由で適用
            targetColor.a = 1.0f;
            tibiaAxisLine.startColor = targetColor;
            tibiaAxisLine.endColor = targetColor;
        }
    }
}