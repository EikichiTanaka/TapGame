using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// リザルト画面でネオンカラーの紙吹雪を上から降らせるUIエフェクトクラス
/// </summary>
public class NeonConfettiShower : MonoBehaviour
{
    /// <summary>
    /// 紙吹雪の情報を保持する内部クラス
    /// </summary>
    private class Confetti
    {
        public RectTransform Rect;
        public Image Image;
        public float Speed;
        public float RotationSpeed;
        public float WobbleSpeed;
        public float WobbleAmount;
        public float TimeOffset;
    }

    private const int MaxConfettiCount = 40;
    private const float MinSize = 15f;
    private const float MaxSize = 35f;
    private const float RectangleProbability = 0.3f;
    private const float RectangleMultiplier = 2f;
    private const float MinSpeed = 100f;
    private const float MaxSpeed = 300f;
    private const float MinRotationSpeed = -200f;
    private const float MaxRotationSpeed = 200f;
    private const float MinWobbleSpeed = 1f;
    private const float MaxWobbleSpeed = 3f;
    private const float MinWobbleAmount = 30f;
    private const float MaxWobbleAmount = 80f;
    private const float MinTimeOffset = 0f;
    private const float MaxTimeOffset = 100f;
    private const float HalfDivisor = 2f;
    private const float SpawnOffset = 50f;
    private const float MinRotationAngle = 0f;
    private const float MaxRotationAngle = 360f;

    [SerializeField]
    private Color bgColor = new Color(0.05f, 0.0f, 0.15f, 1.0f);

    [SerializeField]
    private Color[] neonColors = new Color[]
    {
        new Color(1.0f, 0.0f, 0.5f, 0.8f), // ネオンピンク
        new Color(0.0f, 0.8f, 1.0f, 0.8f), // アクアブルー
        new Color(1.0f, 0.85f, 0.0f, 0.8f), // ネオンイエロー
        new Color(0.2f, 1.0f, 0.2f, 0.8f)  // ネオングリーン
    };

    private List<Confetti> confettiList = new List<Confetti>();
    private RectTransform parentRect;

    /// <summary>
    /// 初期化処理を行い、紙吹雪を生成します
    /// </summary>
    private void Start()
    {
        parentRect = GetComponent<RectTransform>();
        if (parentRect == null) return;

        // 背景色を深い紫のグラデーション風（単色）に設定
        Image bgImage = GetComponent<Image>();
        if (bgImage != null)
        {
            bgImage.color = bgColor;
            bgImage.material = null; // 以前のオーロラマテリアルがあれば解除
        }

        // 指定された数の紙吹雪を生成して初期配置する
        for (int i = 0; i < MaxConfettiCount; i++)
        {
            SpawnConfetti();
        }
    }

    /// <summary>
    /// 新しい紙吹雪オブジェクトを生成してリストに追加します
    /// </summary>
    private void SpawnConfetti()
    {
        // 紙吹雪用のGameObjectを作成
        GameObject obj = new GameObject("Confetti");
        obj.transform.SetParent(transform, false);
        
        RectTransform rect = obj.AddComponent<RectTransform>();
        Image img = obj.AddComponent<Image>();
        img.raycastTarget = false;

        // ランダムな形とサイズを設定
        float width = Random.Range(MinSize, MaxSize);
        float height = Random.Range(MinSize, MaxSize);
        
        // 特定の確率で長方形に変形させる
        if (Random.value < RectangleProbability) height *= RectangleMultiplier;
        
        rect.sizeDelta = new Vector2(width, height);

        // ランダムな色を適用
        img.color = neonColors[Random.Range(0, neonColors.Length)];

        // 紙吹雪の動作パラメータをランダムに決定
        Confetti confetti = new Confetti
        {
            Rect = rect,
            Image = img,
            Speed = Random.Range(MinSpeed, MaxSpeed),
            RotationSpeed = Random.Range(MinRotationSpeed, MaxRotationSpeed),
            WobbleSpeed = Random.Range(MinWobbleSpeed, MaxWobbleSpeed),
            WobbleAmount = Random.Range(MinWobbleAmount, MaxWobbleAmount),
            TimeOffset = Random.Range(MinTimeOffset, MaxTimeOffset)
        };

        // 初期位置を設定し、リストに追加する
        ResetConfettiPosition(confetti, true);
        confettiList.Add(confetti);
    }

    /// <summary>
    /// 紙吹雪の位置と回転をリセットします
    /// </summary>
    /// <param name="confetti">対象の紙吹雪</param>
    /// <param name="randomY">Y座標もランダムにするかどうか</param>
    private void ResetConfettiPosition(Confetti confetti, bool randomY)
    {
        // X座標は常に画面幅内でランダム
        float startX = Random.Range(-parentRect.rect.width / HalfDivisor, parentRect.rect.width / HalfDivisor);
        // 通常は画面上部から降らせる
        float startY = parentRect.rect.height / HalfDivisor + SpawnOffset;
        
        // 初回のみ画面全体に散りばめる
        if (randomY)
        {
            startY = Random.Range(-parentRect.rect.height / HalfDivisor, parentRect.rect.height / HalfDivisor);
        }

        confetti.Rect.anchoredPosition = new Vector2(startX, startY);
        confetti.Rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(MinRotationAngle, MaxRotationAngle));
    }

    /// <summary>
    /// 毎フレームの更新処理で紙吹雪を落下・回転させます
    /// </summary>
    private void Update()
    {
        if (parentRect == null) return;

        // 画面下部の境界を計算
        float bottomY = -parentRect.rect.height / HalfDivisor - SpawnOffset;
        float time = Time.time;

        // すべての紙吹雪を更新する
        foreach (var confetti in confettiList)
        {
            // 落下と揺れを計算して位置を更新
            Vector2 pos = confetti.Rect.anchoredPosition;
            pos.y -= confetti.Speed * Time.deltaTime;
            pos.x += Mathf.Sin((time + confetti.TimeOffset) * confetti.WobbleSpeed) * confetti.WobbleAmount * Time.deltaTime;
            confetti.Rect.anchoredPosition = pos;

            // 紙吹雪を回転させる
            confetti.Rect.Rotate(0f, 0f, confetti.RotationSpeed * Time.deltaTime);

            // 画面下部に消えたら上から再出現させる
            if (pos.y < bottomY)
            {
                ResetConfettiPosition(confetti, false);
            }
        }
    }
}
