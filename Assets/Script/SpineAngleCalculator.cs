using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class SpineAngleCalculator : MonoBehaviour
{
    // 体幹角度計算用のジョイント (中点計算に使用)
    public Transform leftHipJoint; // 左腰
    public Transform rightHipJoint; // 右腰
    public Transform leftShoulderJoint; // 左肩
    public Transform rightShoulderJoint; // 右肩

    // UI表示用 (Unity Editorで割り当てる)
    public TextMeshProUGUI angleTextUI; // TextMeshProUGUIが必要です

    // **【修正点】Line Rendererのベースマテリアルをアセットから参照するためのフィールド**
    // Unity EditorのInspectorで、参照したいアセット（例: MAT_Blue）をここにドラッグ＆ドロップしてください。
    public Material baseLineMaterial;

    // 【修正点】外部スクリプト（TrunkTibiaDifferenceCalculator）が参照するための公開された角度値
    public float currentAngle { get; private set; } = float.NaN; // private set で外部からの変更を防ぐ

    // 体幹軸描画用のLine Renderer
    private LineRenderer spineAxisLine;

    // **変更点: 実行時に複製されたマテリアルインスタンスへの参照を保持**
    private Material spineLineMaterial;

    void Start()
    {
        // --- 1. Line Rendererの動的生成 ---
        spineAxisLine = gameObject.AddComponent<LineRenderer>();
        spineAxisLine.positionCount = 2; // 2点（腰中点と肩中点）のみ

        // --- 2. マテリアルの参照と設定 ---
        if (baseLineMaterial != null)
        {
            // **修正ロジック:** 外部から割り当てられたマテリアルを複製（インスタンス化）して使用します。
            // これにより、Line RendererのstartColor/endColorが反映され、同時に
            // オリジナルのアセットが実行時に変更されるのを防ぎます。
            spineLineMaterial = new Material(baseLineMaterial);
            spineAxisLine.material = spineLineMaterial;
        }
        else
        {
            // 割り当てがない場合のフォールバック
            Debug.LogError("Base Line Material (MAT_Blue Asset) is not assigned in the Inspector! Using fallback Unlit/Color material.");
            spineLineMaterial = new Material(Shader.Find("Unlit/Color"));
            spineAxisLine.material = spineLineMaterial;
        }

        // --- 3. ラインの見た目設定 (強調表示) ---
        spineAxisLine.startWidth = 0.05f;
        spineAxisLine.endWidth = 0.05f;

        // 通常時の初期色を設定 (青)
        Color baseColor = Color.blue;
        baseColor.a = 1.0f; // 不透明にする

        // Line RendererのColorプロパティに設定
        spineAxisLine.startColor = baseColor;
        spineAxisLine.endColor = baseColor;
    }

    void Update()
    {
        CalculateAndVisualizeSpineAngle();
    }

    void CalculateAndVisualizeSpineAngle()
    {
        // ジョイントがすべて割り当てられているかチェック
        if (leftHipJoint == null || rightHipJoint == null ||
            leftShoulderJoint == null || rightShoulderJoint == null)
        {
            if (angleTextUI != null)
            {
                angleTextUI.text = "ジョイント未割り当て";
            }
            spineAxisLine.enabled = false;
            return;
        }
        spineAxisLine.enabled = true;

        // --- 1. 両腰の中点 (Hip Center) を計算 ---
        Vector3 hipPos = (leftHipJoint.position + rightHipJoint.position) / 2f;

        // --- 2. 両肩の中点 (Shoulder Center) を計算 ---
        Vector3 shoulderPos = (leftShoulderJoint.position + rightShoulderJoint.position) / 2f;

        // 3. 体幹ベクトルの定義
        Vector3 torsoVector = shoulderPos - hipPos;

        // 4. 体幹軸ラインの描画 (強調表示)
        spineAxisLine.SetPosition(0, hipPos);
        spineAxisLine.SetPosition(1, shoulderPos);

        // --- 5. 垂直軸 (Y軸) との角度を計算 (3D空間全体で判定) ---
        float angleToVertical = Vector3.Angle(torsoVector, Vector3.up);

        // 【修正点】計算結果を公開プロパティに格納
        currentAngle = angleToVertical;

        // 角度の表示と色による警告
        if (angleTextUI != null)
        {
            angleTextUI.text = $"体幹角度: {angleToVertical:F1}°";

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
            spineAxisLine.startColor = targetColor;
            spineAxisLine.endColor = targetColor;
        }
    }
}