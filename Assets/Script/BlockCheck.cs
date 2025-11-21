using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BlockCheck : MonoBehaviour
{
    public GameObject LeftHips;  // 左腰
    public GameObject RightHips;  // 右腰
    public GameObject LeftKnees;  // 左膝
    public GameObject RightKnees;  // 右膝
    public GameObject LeftFeet;  // 左足
    public GameObject RightFeet;  // 右足

    public TMP_Text textObject; // 腰と膝の警告用
    public TMP_Text LeftKneeWarningText; // 左膝警告用テキストオブジェクト
    public TMP_Text RightKneeWarningText; // 右膝警告用テキストオブジェクト
    public TMP_Text Counter; // カウンター用テキストオブジェクト

    public Color clearColor = Color.green;
    public Color warningColor = Color.red;

    public int successCount = 0; // 成功回数をカウントする変数
    private bool hasCounted = false; // 成功回数をカウントしたかどうかのフラグ


    void Start()
    {
        // 初期状態でテキストオブジェクトを表示しておく
        textObject.gameObject.SetActive(true);
        LeftKneeWarningText.gameObject.SetActive(true); 
        RightKneeWarningText.gameObject.SetActive(true); 
        Counter.gameObject.SetActive(true);


        textObject.color = clearColor;
        LeftKneeWarningText.color = clearColor;
        RightKneeWarningText.color = clearColor;
        Counter.color = clearColor;

        Counter.text = "0"; // カウンターの初期値を設定
    }

    void Update()
    {
        // 左右の腰のy座標の平均を計算
        float averageHipsY = (LeftHips.transform.position.y + RightHips.transform.position.y) / 2;

        // 左右の膝のy座標の平均を計算
        float averageKneesY = (LeftKnees.transform.position.y + RightKnees.transform.position.y) / 2;

        // 腰と膝のy座標の平均値を比較
        if (averageHipsY < averageKneesY)
        {
            // 条件を満たした場合、警告用テキストは緑
            textObject.color = clearColor;
        }
        else
        {
            // それ以外の場合は警告用テキストは赤
            textObject.color = warningColor;
        }

        // 膝と足のx軸とy軸の距離をチェック
        CheckKneePosition(LeftKnees, LeftFeet, LeftKneeWarningText);
        CheckKneePosition(RightKnees, RightFeet, RightKneeWarningText);

        if(AllTextsClear())
            {
            // 全てのテキストがクリア状態ならカウンターを更新
            if (!hasCounted)
            {
                successCount++;
                Counter.text = successCount.ToString();
                hasCounted = true; // 一度だけカウントするためにフラグを立てる
            }
        }
        else
        {
            // どれかのテキストが警告状態ならカウンターをリセット
            hasCounted = false;
        }
    }

    // 膝と足のx軸とz軸の距離を確認し、警告テキストを更新するメソッド
    private void CheckKneePosition(GameObject knee, GameObject foot, TMP_Text warningText)
    {
        // x座標とz座標の差を使ってユークリッド距離を計算
        float distance = Mathf.Sqrt(Mathf.Pow(knee.transform.position.x - foot.transform.position.x, 2) +
                                    Mathf.Pow(knee.transform.position.z - foot.transform.position.z, 2));

        if (distance >= 0.3f)
        {
            // 膝と足の距離が0.3以上の場合、警告メッセージを有効化
            warningText.color = warningColor;
        }
        else
        {
            // 距離が0.3未満の場合、警告メッセージを非表示
            warningText.color = clearColor;
        }
    }

    private bool AllTextsClear()
    {
        // 全てのテキストがクリア状態かどうかをチェック
        return textObject.color == clearColor &&
               LeftKneeWarningText.color == clearColor &&
               RightKneeWarningText.color == clearColor;
    }

}
