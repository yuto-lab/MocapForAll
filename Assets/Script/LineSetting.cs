using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class LineSettings : MonoBehaviour
{
    private LineRenderer lineRenderer;

    void Start()
    {
        // Line Rendererコンポーネントを取得
        lineRenderer = GetComponent<LineRenderer>();

        // 線の太さを設定
        lineRenderer.startWidth = 0.02f; // 始点の太さ
        lineRenderer.endWidth = 0.02f;   // 終点の太さ

        // 線の色を単色に設定
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;
    }
}
