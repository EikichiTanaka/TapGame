using UnityEngine;
using UnityEngine.UI;
// 時間経過やミスタップをトリガーに、UICanvas上にプロシージャルな「ヒビ（亀裂）」を描画するマネージャー
public class ScreenCrackManager : MonoBehaviour
{
    public static ScreenCrackManager Instance { get; private set; }

    public System.Collections.Generic.List<Vector2> CrackPoints { get; private set; } = new System.Collections.Generic.List<Vector2>();

    private RectTransform canvasRect;

    // --- 設定値（マジックナンバー排除） ---
    // 時間前兆ヒビ割れ時の設定
    private const int CrackDepthHighTime = 3;
    private const int CrackDepthMedTime = 4;
    private const int CrackDepthLowTime = 5;
    private const float CrackLengthLowTime = 250f;
    private const float CrackLengthDefault = 150f;
    private const float TimeCrackShakeDuration = 0.15f;
    private const float TimeCrackShakeMag = 6f;

    // ミス時ヒビ割れ時の設定
    private const float MissCrackShakeDuration = 0.2f;
    private const float MissCrackShakeMag = 10f;
    private const int MissCrackBranchesMin = 3;
    private const int MissCrackBranchesMax = 6;
    private const float MissCrackAngleJitter = 15f;
    private const float MissCrackLengthMin = 80f;
    private const float MissCrackLengthMax = 180f;
    private const int MissCrackDepth = 3;

    private void Awake()
    {
        Instance = this;
        canvasRect = GetComponent<RectTransform>();
        if (canvasRect == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null) canvasRect = canvas.GetComponent<RectTransform>();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    // 残り時間に応じたヒビ割れ前兆を発生させる
    public void AddTimeCrack(float remainingTime)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayCrackSound();
        if (ScreenShaker.Instance != null) ScreenShaker.Instance.TriggerShake(TimeCrackShakeDuration, TimeCrackShakeMag);

        Vector2 startPos = GetRandomEdgePosition();
        Vector2 dir = (Vector2.zero - startPos).normalized; // 画面中央へ向かう
        
        int depth = remainingTime <= 5f ? CrackDepthLowTime : (remainingTime <= 10f ? CrackDepthMedTime : CrackDepthHighTime);
        float length = remainingTime <= 5f ? CrackLengthLowTime : CrackLengthDefault;

        GenerateCrackLine(startPos, dir, length, depth);
    }
    // ミス（画面タップ等）位置からヒビ割れ前兆を発生させる
    public void AddMissCrack(Vector2 screenPos)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayCrackSound();
        if (ScreenShaker.Instance != null) ScreenShaker.Instance.TriggerShake(MissCrackShakeDuration, MissCrackShakeMag); // ミス時は少し大きめに揺れる
        
        Vector2 localPos;
        if (canvasRect != null)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, null, out localPos);
        }
        else
        {
            localPos = Vector2.zero;
        }

        // ミス時は全方向にいくつかヒビを走らせる
        int branches = Random.Range(MissCrackBranchesMin, MissCrackBranchesMax);
        for(int i = 0; i < branches; i++)
        {
            float angle = i * (360f / branches) + Random.Range(-MissCrackAngleJitter, MissCrackAngleJitter);
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            GenerateCrackLine(localPos, dir, Random.Range(MissCrackLengthMin, MissCrackLengthMax), MissCrackDepth);
        }
    }
    // 画面の端のランダムな座標を取得する
    private Vector2 GetRandomEdgePosition()
    {
        if (canvasRect == null) return Vector2.zero;

        float width = canvasRect.rect.width;
        float height = canvasRect.rect.height;
        float halfW = width / 2f;
        float halfH = height / 2f;

        int edge = Random.Range(0, 4);
        if (edge == 0) return new Vector2(Random.Range(-halfW, halfW), halfH); // Top
        if (edge == 1) return new Vector2(Random.Range(-halfW, halfW), -halfH); // Bottom
        if (edge == 2) return new Vector2(-halfW, Random.Range(-halfH, halfH)); // Left
        return new Vector2(halfW, Random.Range(-halfH, halfH)); // Right
    }
    // 再帰的にヒビの線分を生成する
    private void GenerateCrackLine(Vector2 startPos, Vector2 dir, float length, int depth)
    {
        if (depth <= 0) return;

        // 線分のばらつき
        float segmentLength = length * Random.Range(0.6f, 1.3f);
        float angleOffset = Random.Range(-30f, 30f);
        Vector2 finalDir = Quaternion.Euler(0, 0, angleOffset) * dir;
        Vector2 endPos = startPos + finalDir * segmentLength;

        CreateLineImage(startPos, endPos, depth);

        // 次の枝分かれ
        int numBranches = Random.Range(1, 3);
        if (depth == 1 && Random.value < 0.6f) numBranches = 1; // 先端は枝分かれしにくい

        for (int i = 0; i < numBranches; i++)
        {
            float branchAngle = Random.Range(-40f, 40f);
            Vector2 branchDir = Quaternion.Euler(0, 0, branchAngle) * finalDir;
            float branchLength = segmentLength * Random.Range(0.6f, 0.9f);
            GenerateCrackLine(endPos, branchDir, branchLength, depth - 1);
        }
    }
    // 2点間に細い白い四角形（Image）を配置して線を描画する
    private void CreateLineImage(Vector2 start, Vector2 end, int depth)
    {
        GameObject lineObj = new GameObject("CrackSegment");
        lineObj.transform.SetParent(this.transform, false);
        lineObj.transform.SetAsLastSibling(); // 常に前面に描画
        
        RectTransform rect = lineObj.AddComponent<RectTransform>();
        Image img = lineObj.AddComponent<Image>();
        
        // 色を真っ白にしつつ、根元ほど不透明で太く、先端ほど薄く細くする
        float alpha = 0.4f + (depth * 0.1f);
        img.color = new Color(0.9f, 0.95f, 1f, alpha); // わずかに青みがかった白（ガラス風）
        
        CrackPoints.Add(start);
        CrackPoints.Add(end);

        Vector2 dir = end - start;
        float dist = dir.magnitude;
        
        rect.anchoredPosition = start + dir / 2f;
        rect.sizeDelta = new Vector2(dist, 1f + depth * 0.8f); // 根元ほど太い
        rect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }
}
