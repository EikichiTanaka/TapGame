using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// プレイヤーのスコアに応じて派手さが変わる、デジタルネオン花火をリザルト画面の背景に打ち上げるエフェクトマネージャー
/// </summary>
public class NeonFireworkManager : MonoBehaviour
{
    private const string LastScoreKey = "LastScore";
    private const string SparkObjectName = "Spark";
    private const int DefaultScore = 0;

    private const int HighScoreThreshold = 5000;
    private const float HighScoreDelay = 0.4f;
    private const int HighScoreSparkCount = 60;
    private const float HighScoreSparkSpeed = 650f;

    private const int MediumScoreThreshold = 2000;
    private const float MediumScoreDelay = 0.8f;
    private const int MediumScoreSparkCount = 40;
    private const float MediumScoreSparkSpeed = 500f;

    private const int LowScoreThreshold = 1000;
    private const float LowScoreDelay = 1.2f;
    private const int LowScoreSparkCount = 25;
    private const float LowScoreSparkSpeed = 400f;

    private const float DefaultDelay = 1.5f;
    private const int DefaultSparkCount = 15;
    private const float DefaultSparkSpeed = 300f;

    private const float DelayMinMultiplier = 0.5f;
    private const float DelayMaxMultiplier = 1.5f;

    private const float HalfDivisor = 2f;
    private const float QuarterDivisor = 4f;
    private const float SpawnPadding = 100f;

    private const float MinRotation = 0f;
    private const float MaxRotation = 360f;

    private const float MinSparkSize = 10f;
    private const float MaxSparkSize = 22f;

    private const float MinSpeedMultiplier = 0.4f;
    private const float MaxSpeedMultiplier = 1.3f;

    private const float MinLifetime = 1.0f;
    private const float MaxLifetime = 1.8f;

    private const float Gravity = 400f;
    private const float BaseDrag = 1f;
    private const float DragMultiplier = 2.5f;
    private const float ColorBlendMultiplier = 2f;

    [SerializeField]
    private Color backgroundColor = new Color(0.02f, 0.0f, 0.08f, 1.0f);

    [SerializeField]
    private Color[] fireworkColors = new Color[] 
    {
        new Color(1f, 0f, 0.5f, 1f), // ピンク
        new Color(0f, 0.8f, 1f, 1f), // シアン
        new Color(1f, 0.85f, 0f, 1f), // イエロー
        new Color(0.2f, 1f, 0.2f, 1f) // グリーン
    };

    private RectTransform parentRect;
    private int score;

    /// <summary>
    /// 初期化処理を行い、花火の打ち上げコルーチンを開始します
    /// </summary>
    private void Start()
    {
        parentRect = GetComponent<RectTransform>();
        if (parentRect == null) return;

        // プレイヤーの最終スコアを取得
        score = PlayerPrefs.GetInt(LastScoreKey, DefaultScore);

        // 背景を花火が映える真夜中の色に設定し、過去のシェーダーがあれば解除
        Image background = GetComponent<Image>();
        if (background != null) 
        {
            background.material = null; 
            background.color = backgroundColor;
        }

        StartCoroutine(FireworkRoutine());
    }

    /// <summary>
    /// 一定間隔で花火を打ち上げ続けるコルーチン
    /// </summary>
    private IEnumerator FireworkRoutine()
    {
        while (true)
        {
            // スコアによる花火の派手さの調整
            float spawnDelay = DefaultDelay;
            int sparkCount = DefaultSparkCount;
            float sparkSpeed = DefaultSparkSpeed;

            if (score > HighScoreThreshold) 
            { 
                spawnDelay = HighScoreDelay; 
                sparkCount = HighScoreSparkCount;  
                sparkSpeed = HighScoreSparkSpeed;
            }
            else if (score > MediumScoreThreshold) 
            { 
                spawnDelay = MediumScoreDelay; 
                sparkCount = MediumScoreSparkCount; 
                sparkSpeed = MediumScoreSparkSpeed; 
            }
            else if (score > LowScoreThreshold) 
            { 
                spawnDelay = LowScoreDelay; 
                sparkCount = LowScoreSparkCount; 
                sparkSpeed = LowScoreSparkSpeed; 
            }

            SpawnFirework(sparkCount, sparkSpeed);
            
            // ランダムな間隔で次を打ち上げる
            yield return new WaitForSeconds(Random.Range(spawnDelay * DelayMinMultiplier, spawnDelay * DelayMaxMultiplier));
        }
    }

    /// <summary>
    /// 画面内に花火を生成して散らせます
    /// </summary>
    /// <param name="sparkCount">火花の数</param>
    /// <param name="baseSpeed">基本となる速度</param>
    private void SpawnFirework(int sparkCount, float baseSpeed)
    {
        // 画面内のランダムな位置に打ち上げを計算する
        Vector2 spawnPos = new Vector2(
            Random.Range(-parentRect.rect.width / HalfDivisor + SpawnPadding, parentRect.rect.width / HalfDivisor - SpawnPadding),
            Random.Range(-parentRect.rect.height / QuarterDivisor, parentRect.rect.height / HalfDivisor - SpawnPadding)
        );

        // 爆発のベース色をランダムに2色選択する
        Color mainColor = fireworkColors[Random.Range(0, fireworkColors.Length)];
        Color subColor = fireworkColors[Random.Range(0, fireworkColors.Length)];

        // 火花を指定数生成する
        for (int i = 0; i < sparkCount; i++)
        {
            GameObject sparkObj = new GameObject(SparkObjectName);
            sparkObj.transform.SetParent(transform, false);
            
            RectTransform rect = sparkObj.AddComponent<RectTransform>();
            Image img = sparkObj.AddComponent<Image>();
            img.raycastTarget = false;
            
            // 四角形をランダムに回転させる
            rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(MinRotation, MaxRotation));
            
            // メイン色とサブ色をランダムにブレンドする
            img.color = Color.Lerp(mainColor, subColor, Random.value);
            
            // サイズを決定する
            float size = Random.Range(MinSparkSize, MaxSparkSize);
            rect.sizeDelta = new Vector2(size, size);
            rect.anchoredPosition = spawnPos;
            
            // 放射状のランダムな速度ベクトルを計算する
            float angle = Random.Range(MinRotation, Mathf.PI * HalfDivisor);
            float speed = Random.Range(baseSpeed * MinSpeedMultiplier, baseSpeed * MaxSpeedMultiplier);
            Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

            StartCoroutine(AnimateSpark(rect, img, velocity));
        }
    }

    /// <summary>
    /// 火花の動きをアニメーションさせるコルーチン
    /// </summary>
    /// <param name="rect">対象のRectTransform</param>
    /// <param name="img">対象のImage</param>
    /// <param name="velocity">初期速度</param>
    private IEnumerator AnimateSpark(RectTransform rect, Image img, Vector2 velocity)
    {
        float lifetime = Random.Range(MinLifetime, MaxLifetime);
        float elapsed = 0f;
        Color startColor = img.color;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            
            // 下方向への重力を適用する
            velocity.y -= Gravity * Time.deltaTime;
            // 空気抵抗で徐々に減速させる
            velocity *= (BaseDrag - DragMultiplier * Time.deltaTime);

            rect.anchoredPosition += velocity * Time.deltaTime;
            
            // 時間経過でフェードアウトと縮小を行う
            float normalizedTime = elapsed / lifetime;
            float alpha = BaseDrag - normalizedTime;
            
            // 色を白っぽく光らせてから本来の色へ戻す
            Color currentColor = Color.Lerp(Color.white, startColor, normalizedTime * ColorBlendMultiplier);
            currentColor.a = alpha * startColor.a;
            img.color = currentColor;
            
            rect.localScale = Vector3.one * alpha;

            yield return null;
        }
        
        Destroy(rect.gameObject);
    }
}
