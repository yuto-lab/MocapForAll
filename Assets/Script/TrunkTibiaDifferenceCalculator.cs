using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class TrunkTibiaDifferenceCalculator : MonoBehaviour
{
    // === 外部スクリプトへの参照 (Inspectorで割り当て必須) ===
    // 体幹角度計算スクリプトのインスタンス
    public SpineAngleCalculator spineCalculator;
    // 脛角度計算スクリプトのインスタンス
    public TibiaAngleCalculator tibiaCalculator;

    // UI表示用 (Unity Editorで割り当てる)
    public TextMeshProUGUI differenceTextUI; // 差分フィードバック用 

    void Update()
    {
        CalculateAndVisualizeTrunkTibiaDifference();
    }

    void CalculateAndVisualizeTrunkTibiaDifference()
    {
        // 参照オブジェクトとUIのチェック
        if (spineCalculator == null || tibiaCalculator == null)
        {
            if (differenceTextUI != null) differenceTextUI.text = "計算スクリプトが未割り当て";
            return;
        }

        // 外部スクリプトから角度の値を取得
        float spineAngle = spineCalculator.currentAngle;
        float tibiaAngle = tibiaCalculator.currentAngle;

        if (float.IsNaN(spineAngle) || float.IsNaN(tibiaAngle))
        {
            if (differenceTextUI != null) differenceTextUI.text = "角度計算待機中...";
            return;
        }

        if (differenceTextUI == null) return;

        // Straub & Powers (2024) の基準: 体幹角度 - 脛角度
        float angleDifference = spineAngle - tibiaAngle;
        const float tolerance = 10.0f; // 許容範囲: +/- 10度
        bool isNeutralBias = Mathf.Abs(angleDifference) <= tolerance;

        if (isNeutralBias)
        {
            differenceTextUI.text = $"バランス: {angleDifference:F1}° (中立)";
            differenceTextUI.color = Color.green;
        }
        else
        {
            // ポジティブな差 (体幹前傾過多) -> ヒップ優位バイアス
            // ネガティブな差 (脛骨前進過多) -> ニー優位バイアス
            string biasType = angleDifference > tolerance ? "ヒップ優位（体幹前傾過多）" : "ニー優位（膝前進過多）";

            differenceTextUI.text = $"バランス警告: {angleDifference:F1}° ({biasType})";
            differenceTextUI.color = Color.red;
        }
    }
}