using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 時間経過やミスタップをトリガーに、UICanvas上にプロシージャルな「ヒビ（亀裂）」を描画するマネージャー
/// </summary>
public class ScreenCrackManager : MonoBehaviour
{
    /// <summary>
    /// 画面ヒビ割れマネージャーのシングルトンインスタンスを取得します。
    /// </summary>
    public static ScreenCrackManager Instance { get; private set; }

    /// <summary>
    /// ヒビを定義する頂点のリストを取得します。
    /// </summary>
    public List<Vector2> CrackPoints { get; private set; } = new List<Vector2>();

    private RectTransform canvasRectTransform;

    // --- 設定値（マジックナンバー排除） ---
    // 時間前兆ヒビ割れ時の設定
    private const int CrackDepthHighTime = 3;
    private const int CrackDepthMediumTime = 4;
    private const int CrackDepthLowTime = 5;
    private const float CrackLengthLowTime = 250f;
    private const float CrackLengthDefault = 150f;
    private const float TimeCrackShakeDuration = 0.15f;
    private const float TimeCrackShakeMagnitude = 6f;

    // ミス時ヒビ割れ時の設定
    private const float MissCrackShakeDuration = 0.2f;
    private const float MissCrackShakeMagnitude = 10f;
    private const int MissCrackBranchesMinimum = 3;
    private const int MissCrackBranchesMaximum = 6;
    private const float MissCrackAngleJitter = 15f;
    private const float MissCrackLengthMinimum = 80f;
    private const float MissCrackLengthMaximum = 180f;
    private const int MissCrackDepth = 3;

    private const float LowTimeThreshold = 5f;
    private const float MediumTimeThreshold = 10f;
    private const float CenterDivisor = 2f;
    private const float FullCircleDegrees = 360f;
    private const int EdgeCount = 4;
    private const int TopEdgeIndex = 0;
    private const int BottomEdgeIndex = 1;
    private const int LeftEdgeIndex = 2;
    private const float SegmentLengthMinimumMultiplier = 0.6f;
    private const float SegmentLengthMaximumMultiplier = 1.3f;
    private const float AngleOffsetMinimum = -30f;
    private const float AngleOffsetMaximum = 30f;
    private const int MinimumBranchCount = 1;
    private const int MaximumBranchCount = 3;
    private const float BranchProbabilityThreshold = 0.6f;
    private const float BranchAngleMinimum = -40f;
    private const float BranchAngleMaximum = 40f;
    private const float BranchLengthMinimumMultiplier = 0.6f;
    private const float BranchLengthMaximumMultiplier = 0.9f;
    private const float BaseAlpha = 0.4f;
    private const float DepthAlphaMultiplier = 0.1f;
    private const float ColorRed = 0.9f;
    private const float ColorGreen = 0.95f;
    private const float ColorBlue = 1f;
    private const float LineThicknessBase = 1f;
    private const float DepthThicknessMultiplier = 0.8f;
    private const string CrackSegmentName = "CrackSegment";

    /// <summary>
    /// シングルトンインスタンスとキャンバスの参照を初期化します。
    /// </summary>
    private void Awake()
    {
        Instance = this;
        canvasRectTransform = GetComponent<RectTransform>();
        if (canvasRectTransform == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null) 
            {
                canvasRectTransform = canvas.GetComponent<RectTransform>();
            }
        }
    }

    /// <summary>
    /// オブジェクト破棄時にシングルトンインスタンスをクリーンアップします。
    /// </summary>
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// 残り時間に応じたヒビ割れ前兆を発生させる
    /// </summary>
    public void AddTimeCrack(float remainingTime)
    {
        if (SoundManager.Instance != null) 
        {
            SoundManager.Instance.PlayCrackSound();
        }
        if (ScreenShaker.Instance != null) 
        {
            ScreenShaker.Instance.TriggerShake(TimeCrackShakeDuration, TimeCrackShakeMagnitude);
        }

        Vector2 startPosition = GetRandomEdgePosition();
        
        // 画面中央へ向かう
        Vector2 direction = (Vector2.zero - startPosition).normalized; 
        
        int depth = remainingTime <= LowTimeThreshold ? CrackDepthLowTime : (remainingTime <= MediumTimeThreshold ? CrackDepthMediumTime : CrackDepthHighTime);
        float length = remainingTime <= LowTimeThreshold ? CrackLengthLowTime : CrackLengthDefault;

        GenerateCrackLine(startPosition, direction, length, depth);
    }

    /// <summary>
    /// ミス（画面タップ等）位置からヒビ割れ前兆を発生させる
    /// </summary>
    public void AddMissCrack(Vector2 screenPosition)
    {
        if (SoundManager.Instance != null) 
        {
            SoundManager.Instance.PlayCrackSound();
        }
        
        // ミス時は少し大きめに揺れる
        if (ScreenShaker.Instance != null) 
        {
            ScreenShaker.Instance.TriggerShake(MissCrackShakeDuration, MissCrackShakeMagnitude); 
        }
        
        Vector2 localPosition;
        if (canvasRectTransform != null)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, screenPosition, null, out localPosition);
        }
        else
        {
            localPosition = Vector2.zero;
        }

        // ミス時は全方向にいくつかヒビを走らせる
        int numberOfBranches = Random.Range(MissCrackBranchesMinimum, MissCrackBranchesMaximum);
        for(int index = 0; index < numberOfBranches; index++)
        {
            float angle = index * (FullCircleDegrees / numberOfBranches) + Random.Range(-MissCrackAngleJitter, MissCrackAngleJitter);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            GenerateCrackLine(localPosition, direction, Random.Range(MissCrackLengthMinimum, MissCrackLengthMaximum), MissCrackDepth);
        }
    }

    /// <summary>
    /// 画面の端のランダムな座標を取得する
    /// </summary>
    private Vector2 GetRandomEdgePosition()
    {
        if (canvasRectTransform == null) 
        {
            return Vector2.zero;
        }

        float canvasWidth = canvasRectTransform.rect.width;
        float canvasHeight = canvasRectTransform.rect.height;
        float halfWidth = canvasWidth / CenterDivisor;
        float halfHeight = canvasHeight / CenterDivisor;

        int randomEdgeIndex = Random.Range(0, EdgeCount);
        if (randomEdgeIndex == TopEdgeIndex) 
        {
            return new Vector2(Random.Range(-halfWidth, halfWidth), halfHeight);
        }
        if (randomEdgeIndex == BottomEdgeIndex) 
        {
            return new Vector2(Random.Range(-halfWidth, halfWidth), -halfHeight);
        }
        if (randomEdgeIndex == LeftEdgeIndex) 
        {
            return new Vector2(-halfWidth, Random.Range(-halfHeight, halfHeight));
        }
        return new Vector2(halfWidth, Random.Range(-halfHeight, halfHeight));
    }

    /// <summary>
    /// 再帰的にヒビの線分を生成する
    /// </summary>
    private void GenerateCrackLine(Vector2 startPosition, Vector2 direction, float length, int depth)
    {
        if (depth <= 0) 
        {
            return;
        }

        // 線分のばらつき
        float segmentLength = length * Random.Range(SegmentLengthMinimumMultiplier, SegmentLengthMaximumMultiplier);
        float angleOffset = Random.Range(AngleOffsetMinimum, AngleOffsetMaximum);
        Vector2 finalDirection = Quaternion.Euler(0, 0, angleOffset) * direction;
        Vector2 endPosition = startPosition + finalDirection * segmentLength;

        CreateLineImage(startPosition, endPosition, depth);

        // 次の枝分かれ
        int numberOfBranches = Random.Range(MinimumBranchCount, MaximumBranchCount);
        
        // 先端は枝分かれしにくい
        if (depth == 1 && Random.value < BranchProbabilityThreshold) 
        {
            numberOfBranches = 1;
        }

        for (int index = 0; index < numberOfBranches; index++)
        {
            float branchAngle = Random.Range(BranchAngleMinimum, BranchAngleMaximum);
            Vector2 branchDirection = Quaternion.Euler(0, 0, branchAngle) * finalDirection;
            float branchLength = segmentLength * Random.Range(BranchLengthMinimumMultiplier, BranchLengthMaximumMultiplier);
            GenerateCrackLine(endPosition, branchDirection, branchLength, depth - 1);
        }
    }

    /// <summary>
    /// 2点間に細い白い四角形（Image）を配置して線を描画する
    /// </summary>
    private void CreateLineImage(Vector2 startPosition, Vector2 endPosition, int depth)
    {
        GameObject lineObject = new GameObject(CrackSegmentName);
        lineObject.transform.SetParent(this.transform, false);
        
        // 常に前面に描画
        lineObject.transform.SetAsLastSibling(); 
        
        RectTransform crackRectTransform = lineObject.AddComponent<RectTransform>();
        Image crackImage = lineObject.AddComponent<Image>();
        
        // 色を真っ白にしつつ、根元ほど不透明で太く、先端ほど薄く細くする
        float alphaValue = BaseAlpha + (depth * DepthAlphaMultiplier);
        
        // わずかに青みがかった白（ガラス風）
        crackImage.color = new Color(ColorRed, ColorGreen, ColorBlue, alphaValue); 
        
        CrackPoints.Add(startPosition);
        CrackPoints.Add(endPosition);

        Vector2 direction = endPosition - startPosition;
        float distance = direction.magnitude;
        
        crackRectTransform.anchoredPosition = startPosition + direction / CenterDivisor;
        
        // 根元ほど太い
        crackRectTransform.sizeDelta = new Vector2(distance, LineThicknessBase + depth * DepthThicknessMultiplier); 
        crackRectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }
}
