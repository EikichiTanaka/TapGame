using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
// ゲーム共通のシンボルである「的（ターゲット）」の巨大化と破裂（ポップ）を模した滑らかな画面遷移を管理するクラス
public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [SerializeField] private RectTransform canvasTransform = default;
    [SerializeField] private CanvasGroup fadeCanvasGroup = default;
    [SerializeField] private Image fullScreenOverlayImage = default;

    // --- 演出設定定数（マジックナンバーの排除） ---
    private const float OutDuration = 0.4f;            // 的が巨大化して画面を隠すまでの時間（秒）
    private const float InDuration = 0.4f;             // シーン切り替え後に覆いが消えるまでの時間（秒）
    private const float MaxTargetScale = 45f;          // 画面全体を完全に覆うための的の最大拡大スケール
    private const float BurstParticleDuration = 0.5f;   // 破片が飛び散って消えるまでの時間（秒）
    private const int BurstParticleCount = 12;         // 破裂時に飛び散る破片（パーティクル）の数

    // --- 的のカラーテーマパレット（実際の的と合わせた鮮やかな色合い） ---
    private static readonly Color[] ThemeColors = new Color[]
    {
        new Color(1f, 0.2f, 0.2f, 1f),   // 赤 (Normal)
        new Color(0.2f, 0.8f, 0.2f, 1f), // 緑 (Time)
        new Color(0.2f, 0.2f, 1f, 1f),   // 青 (Bomb)
        new Color(1f, 0.8f, 0f, 1f)      // 金 (Gold)
    };

    // --- 内部キャッシュ・状態 ---
    private Sprite circleSprite;
    private bool isTransitioning = false;

    // 破裂（ポップ）演出用パーティクルとしての情報を保持する構造体
    private struct TransitionParticle
    {
        public RectTransform transform;
        public Image image;
        public Vector2 velocity;
        public float baseSpeed;
    }



    // 画面割れ（グラスクラッシュ）演出用の破片情報を保持するクラス
    private class ShatterShard
    {
        public RectTransform transform;
        public TriangleImage triangleImage;
        public Vector2 velocity;
        public Vector3 angularVelocity3D;
        public Vector2 nearestCrack;
        public float distToCrack;
    }

    // ゲーム起動時に自動的にマネージャーを生成し、どのシーンから開始してもトランジションが機能するようにします
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        if (Instance == null)
        {
            GameObject managerObject = new GameObject("SceneTransitionManager");
            Instance = managerObject.AddComponent<SceneTransitionManager>();
            DontDestroyOnLoad(managerObject);
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            // 重複を防ぐため、既にシングルトンインスタンスがある場合は自身を破棄します
            Destroy(gameObject);
            return;
        }

        // 動的な円形グラフィックの初期生成
        if (circleSprite == null)
        {
            circleSprite = CreateCircleSprite();
        }

        // 必要なUIキャンバスが存在しない場合は自動構築します
        EnsureFadeCanvasExists();
    }

    private void Start()
    {
        // 最初のシーンに対応するBGMを再生します
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnDestroy()
    {
        // メモリリークを防止するため、動的に生成したテクスチャおよびスプライトを明示的に解放します
        if (circleSprite != null)
        {
            if (circleSprite.texture != null)
            {
                Destroy(circleSprite.texture);
            }
            Destroy(circleSprite);
        }
    }
    // 現在の画面でタップされた位置から的を巨大化させ、指定シーンロード後に破裂演出を行いながら遷移します
    public void LoadSceneWithFade(string sceneName)
    {
        // 多重遷移や連打によるバグを防ぐため、遷移中は何もしない
        if (isTransitioning) return;
        
        StartCoroutine(FadeAndLoadCoroutine(sceneName));
    }
    // 現在のゲーム画面をキャプチャし、バラバラに砕け散るガラスクラッシュ演出を行いながら指定シーンへ遷移します
    public void LoadSceneWithShatter(string sceneName)
    {
        // 多重遷移を防ぐため、遷移中は入力を受け付けません
        if (isTransitioning) return;
        
        StartCoroutine(ShatterAndLoadCoroutine(sceneName));
    }
    // 画面遷移の演出工程を一括制御するメインコルーチン
    private IEnumerator FadeAndLoadCoroutine(string sceneName)
    {
        isTransitioning = true;
        
        // 演出中の誤タップを防ぐため、レイキャストをブロックします
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.blocksRaycasts = true;
        }

        // ご要望に従い、演出の起点をタップ位置ではなく「画面中央（ローカル座標 zero）」に統一します
        Vector2 centerPosition = Vector2.zero;

        // 毎回異なる楽しさを出すため、今回の遷移カラーをランダムに決定
        Color themeColor = ThemeColors[Random.Range(0, ThemeColors.Length)];

        // 的の3重サークル構造UIを画面中央に動的生成
        GameObject transitionTarget = CreateTargetUI(centerPosition, themeColor);
        RectTransform targetRect = transitionTarget.GetComponent<RectTransform>();

        // 【巨大化フェーズ】的が回転し、弾むように拡大して画面を覆い尽くします
        float elapsedTime = 0f;
        while (elapsedTime < OutDuration)
        {
            float progress = elapsedTime / OutDuration;
            // イーズアウト（減速）のカーブをベースに適用
            float easeOutT = 1f - Mathf.Pow(1f - progress, 3f);
            
            // 改善案：拡大の最後に少しだけ行き過ぎてから元のスケールに戻る「弾性（バウンス）演出」を追加
            float scaleFactor;
            if (progress < 0.8f)
            {
                scaleFactor = Mathf.Lerp(0f, 1.1f, progress / 0.8f);
            }
            else
            {
                scaleFactor = Mathf.Lerp(1.1f, 1.0f, (progress - 0.8f) / 0.2f);
            }
            float scale = scaleFactor * MaxTargetScale;
            targetRect.localScale = new Vector3(scale, scale, 1f);

            // 改善案：時計回りにスピンしながら拡大することで、よりダイナミックな躍動感をプラス
            targetRect.localRotation = Quaternion.Euler(0f, 0f, easeOutT * -180f);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        targetRect.localScale = new Vector3(MaxTargetScale, MaxTargetScale, 1f);
        targetRect.localRotation = Quaternion.identity;

        // 画面が完全に覆われた瞬間に、完全な遮蔽用フルスクリーンイメージをアクティブ化
        if (fullScreenOverlayImage != null)
        {
            fullScreenOverlayImage.color = themeColor;
            fadeCanvasGroup.alpha = 1f;
        }

        // 役目を終えた拡大中の的UIオブジェクトを破棄（フルスクリーンイメージが裏を隠し続けます）
        Destroy(transitionTarget);

        // 暗転した状態で新しいシーンをロード
        SceneManager.LoadScene(sceneName);

        // BGMの切り替えを実行
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(sceneName);
        }

        // ロードの引っかかりを考慮し、わずかに1フレームだけ次の演出まで猶予を置きます
        yield return null;

        // 遷移先に入った瞬間に、画面中央から破片を飛び散らせる破裂演出を開始
        StartCoroutine(BurstParticlesCoroutine(centerPosition, themeColor));

        // 【フェードインフェーズ】フルスクリーン遮蔽パネルを滑らかにフェードアウト
        elapsedTime = 0f;
        while (elapsedTime < InDuration)
        {
            float progress = elapsedTime / InDuration;
            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 1f - progress;
            }
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // すべての処理が終了したため、画面タップのブロックを解除して状態をクリア
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }
        
        if (fullScreenOverlayImage != null)
        {
            fullScreenOverlayImage.color = Color.clear;
        }

        isTransitioning = false;
    }
    // シーン遷移完了時に、画面中央から破片が飛び散るポップ演出を制御するコルーチン
    private IEnumerator BurstParticlesCoroutine(Vector2 position, Color color)
    {
        const float ShockwaveSize = 100f;
        const float ShockwaveStartScale = 0.1f;
        const float ShockwaveAlpha = 0.8f;
        const float ShakeDuration = 0.2f;
        const float ShakeMagHeavy = 15f;
        const float ShakeMagNormal = 8f;

        // 改善案：破裂感を最大化するための「ショックウェーブ（衝撃波）」エフェクトの動的作成
        GameObject shockwaveObject = new GameObject("TransitionShockwave", typeof(RectTransform), typeof(Image));
        shockwaveObject.transform.SetParent(canvasTransform, false);
        RectTransform shockwaveRect = shockwaveObject.GetComponent<RectTransform>();
        shockwaveRect.anchoredPosition = position;
        shockwaveRect.sizeDelta = new Vector2(ShockwaveSize, ShockwaveSize);
        shockwaveRect.localScale = new Vector3(ShockwaveStartScale, ShockwaveStartScale, 1f);

        Image shockwaveImage = shockwaveObject.GetComponent<Image>();
        shockwaveImage.sprite = circleSprite;
        shockwaveImage.color = new Color(1f, 1f, 1f, ShockwaveAlpha); // 半透明の白
        shockwaveImage.raycastTarget = false;

        // 改善案：的のカラーに対応する効果音（SoundManager）と画面揺れ（ScreenShaker）をトリガーします
        if (SoundManager.Instance != null)
        {
            if (color == ThemeColors[0]) SoundManager.Instance.PlaySe(TargetType.Normal);      // 赤 ➡️ ポップ音
            else if (color == ThemeColors[1]) SoundManager.Instance.PlaySe(TargetType.Time);   // 緑 ➡️ チャイム音
            else if (color == ThemeColors[2]) SoundManager.Instance.PlaySe(TargetType.Bomb);   // 青 ➡️ 爆発音
            else if (color == ThemeColors[3]) SoundManager.Instance.PlaySe(TargetType.Gold);   // 金 ➡️ シャイーン音
        }

        if (ScreenShaker.Instance != null)
        {
            // 青（爆弾色）の時は他よりも少し激しめに画面を揺らします
            float shakeMagnitude = (color == ThemeColors[2]) ? ShakeMagHeavy : ShakeMagNormal;
            ScreenShaker.Instance.TriggerShake(ShakeDuration, shakeMagnitude);
        }

        // 破片パーティクルの生成
        int particleCount = 24; // 破片の数を増やして豪華に
        TransitionParticle[] particles = new TransitionParticle[particleCount];

        for (int i = 0; i < particleCount; i++)
        {
            GameObject particleObject = new GameObject("TransitionParticle", typeof(RectTransform), typeof(Image));
            particleObject.transform.SetParent(canvasTransform, false);

            RectTransform particleRect = particleObject.GetComponent<RectTransform>();
            particleRect.anchoredPosition = position;
            
            // 粒子ごとに大きな差をつけたサイズを設定（15〜60ピクセル）
            float particleSize = Random.Range(15f, 60f);
            particleRect.sizeDelta = new Vector2(particleSize, particleSize);

            Image particleImage = particleObject.GetComponent<Image>();
            particleImage.sprite = circleSprite;
            // 破片の色を的のカラーにしつつ、少し明度をランダムに変えてバラエティを出す
            float brightness = Random.Range(0.8f, 1.2f);
            Color particleColor = new Color(color.r * brightness, color.g * brightness, color.b * brightness, 1f);
            particleImage.color = particleColor;
            particleImage.raycastTarget = false;

            // 円状に均等分散させた角度にランダムな微調整を加えたベクトルを作成
            float angle = i * (360f / particleCount) + Random.Range(-10f, 10f);
            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            // 爆発の初速をかなり高速（600〜1500ピクセル/秒）に引き上げ
            float speed = Random.Range(600f, 1500f);

            particles[i] = new TransitionParticle
            {
                transform = particleRect,
                image = particleImage,
                velocity = direction,
                baseSpeed = speed
            };
        }

        // 重力定数（放物線を描いて落下させる）
        float gravity = 900f;
        float elapsedTime = 0f;
        
        while (elapsedTime < BurstParticleDuration)
        {
            float progress = elapsedTime / BurstParticleDuration;

            // 衝撃波（ショックウェーブ）の更新：最初の0.15秒で一瞬で広がって消える
            if (shockwaveObject != null)
            {
                float shockwaveProgress = elapsedTime / 0.15f;
                if (shockwaveProgress < 1f)
                {
                    float shockwaveScale = Mathf.Lerp(0.1f, 8f, shockwaveProgress);
                    shockwaveRect.localScale = new Vector3(shockwaveScale, shockwaveScale, 1f);
                    
                    Color shockwaveColor = shockwaveImage.color;
                    shockwaveColor.a = Mathf.Lerp(0.8f, 0f, shockwaveProgress);
                    shockwaveImage.color = shockwaveColor;
                }
                else
                {
                    Destroy(shockwaveObject);
                }
            }

            // 爆発特有の「瞬間的な吹き出しと急ブレーキ」を表現するため、減速カーブを急峻（4乗）にします
            float speedFactor = Mathf.Pow(1f - progress, 4f);

            for (int i = 0; i < particleCount; i++)
            {
                if (particles[i].transform != null)
                {
                    // 放射状の移動に重力（下方向への落下）をブレンドして放物線にする
                    Vector2 movement = particles[i].velocity * (particles[i].baseSpeed * speedFactor * Time.deltaTime);
                    movement.y -= gravity * progress * Time.deltaTime; // 時間経過とともに落下速度が増す
                    particles[i].transform.anchoredPosition += movement;
                    
                    // 破片がフェードアウトすると同時に、スケールも徐々に縮小（1 ➡️ 0）させます
                    float currentScale = 1f - progress;
                    particles[i].transform.localScale = new Vector3(currentScale, currentScale, 1f);

                    Color particleColor = particles[i].image.color;
                    particleColor.a = 1f - progress;
                    particles[i].image.color = particleColor;
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 使用済みの破片オブジェクト群をすべてクリーンアップ
        if (shockwaveObject != null)
        {
            Destroy(shockwaveObject);
        }
        for (int i = 0; i < particleCount; i++)
        {
            if (particles[i].transform != null)
            {
                Destroy(particles[i].transform.gameObject);
            }
        }
    }
    // アンチエイリアスが適用された滑らかな白丸（Circle）スプライトを動的に作成します
    private Sprite CreateCircleSprite()
    {
        int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        float center = size / 2f;
        float radius = size / 2f - 2f; // 境界線のアンチエイリアスのために1〜2ピクセルのマージンを設ける

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                if (distance <= radius)
                {
                    // アンチエイリアス処理：端に近づくにつれてアルファ値を滑らかにフェードさせる
                    float alpha = Mathf.Clamp01(radius - distance + 0.5f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
    }
    // 3重のリングで構成される、ゲーム中の的（ターゲット）のデザインUIオブジェクトを構築します
    private GameObject CreateTargetUI(Vector2 position, Color color)
    {
        // 親コンテナ
        GameObject targetContainer = new GameObject("TransitionTarget", typeof(RectTransform));
        targetContainer.transform.SetParent(canvasTransform, false);
        
        RectTransform containerRect = targetContainer.GetComponent<RectTransform>();
        containerRect.anchoredPosition = position;
        containerRect.sizeDelta = new Vector2(150f, 150f);
        targetContainer.transform.localScale = Vector3.zero;

        // 1. 外枠 (Outer Ring) - テーマカラー適用
        GameObject outerRing = new GameObject("OuterRing", typeof(RectTransform), typeof(Image));
        outerRing.transform.SetParent(targetContainer.transform, false);
        RectTransform outerRect = outerRing.GetComponent<RectTransform>();
        outerRect.anchorMin = Vector2.zero;
        outerRect.anchorMax = Vector2.one;
        outerRect.sizeDelta = Vector2.zero;
        
        Image outerImage = outerRing.GetComponent<Image>();
        outerImage.sprite = circleSprite;
        outerImage.color = color;
        outerImage.raycastTarget = false;

        // 2. 内枠 (Inner Ring) - 白
        GameObject innerRing = new GameObject("InnerRing", typeof(RectTransform), typeof(Image));
        innerRing.transform.SetParent(targetContainer.transform, false);
        RectTransform innerRect = innerRing.GetComponent<RectTransform>();
        innerRect.anchorMin = new Vector2(0.15f, 0.15f);
        innerRect.anchorMax = new Vector2(0.85f, 0.85f);
        innerRect.sizeDelta = Vector2.zero;
        
        Image innerImage = innerRing.GetComponent<Image>();
        innerImage.sprite = circleSprite;
        innerImage.color = Color.white;
        innerImage.raycastTarget = false;

        // 3. 中心点 (Center Dot) - テーマカラー適用
        GameObject centerDot = new GameObject("CenterDot", typeof(RectTransform), typeof(Image));
        centerDot.transform.SetParent(targetContainer.transform, false);
        RectTransform centerRect = centerDot.GetComponent<RectTransform>();
        centerRect.anchorMin = new Vector2(0.4f, 0.4f);
        centerRect.anchorMax = new Vector2(0.6f, 0.6f);
        centerRect.sizeDelta = Vector2.zero;
        
        Image centerImage = centerDot.GetComponent<Image>();
        centerImage.sprite = circleSprite;
        centerImage.color = color;
        centerImage.raycastTarget = false;

        return targetContainer;
    }
    // トランジションに必要な最前面Canvasおよび遮蔽用Imageを自動で生成・確認します
    private void EnsureFadeCanvasExists()
    {
        if (canvasTransform != null) return;

        // トランジション描画用の最前面UIキャンバスの作成
        GameObject canvasObject = new GameObject("FadeCanvas");
        canvasObject.transform.SetParent(transform);
        
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // 他のいかなるUIよりも手前に描画する
        
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();
        canvasTransform = canvasObject.GetComponent<RectTransform>();

        // 予備・完全遮蔽用のフルスクリーンイメージ
        GameObject imageObject = new GameObject("FadeImage");
        imageObject.transform.SetParent(canvasTransform, false);
        
        fullScreenOverlayImage = imageObject.AddComponent<Image>();
        fullScreenOverlayImage.color = Color.clear;

        RectTransform rectTransform = fullScreenOverlayImage.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = Vector2.zero;

        // キャンバス全体の透過度を制御し、入力ブロックを連動させるCanvasGroup
        fadeCanvasGroup = imageObject.AddComponent<CanvasGroup>();
        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.blocksRaycasts = false;
    }
    // 画面キャプチャを取得し、グリッド状に分割した破片を落下させてシーンを切り替えるコルーチン
    private IEnumerator ShatterAndLoadCoroutine(string sceneName)
    {
        isTransitioning = true;
        
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.blocksRaycasts = true;
        }

        // 描画が完全に終わるフレームの最後まで待機
        yield return new WaitForEndOfFrame();
        Texture2D screenshotTexture = ScreenCapture.CaptureScreenshotAsTexture();
        
        // スパイク吸収
        yield return null;

        if (screenshotTexture == null)
        {
            SceneManager.LoadScene(sceneName);
            if (fadeCanvasGroup != null) fadeCanvasGroup.blocksRaycasts = false;
            isTransitioning = false;
            yield break;
        }

        GameObject shatterContainer = new GameObject("ShatterContainer", typeof(RectTransform));
        shatterContainer.transform.SetParent(canvasTransform, false);
        RectTransform containerRect = shatterContainer.GetComponent<RectTransform>();
        containerRect.anchorMin = Vector2.zero;
        containerRect.anchorMax = Vector2.one;
        containerRect.sizeDelta = Vector2.zero;

        float screenWidth = canvasTransform.rect.width;
        float screenHeight = canvasTransform.rect.height;
        Vector2 screenCenter = new Vector2(screenWidth / 2f, screenHeight / 2f);

        const int GridColumns = 14;
        const int GridRows = 24;
        const float GridJitterRatio = 0.48f;
        float cellWidth = screenWidth / GridColumns;
        float cellHeight = screenHeight / GridRows;

        // 白背景フラッシュ（ヒビ割れライン表現）用コンテナ
        GameObject flashContainer = new GameObject("FlashContainer", typeof(RectTransform), typeof(Image));
        flashContainer.transform.SetParent(shatterContainer.transform, false);
        RectTransform flashRect = flashContainer.GetComponent<RectTransform>();
        flashRect.anchorMin = Vector2.zero;
        flashRect.anchorMax = Vector2.one;
        flashRect.sizeDelta = Vector2.zero;
        Image flashImage = flashContainer.GetComponent<Image>();
        flashImage.color = Color.white;

        Vector2[,] gridPoints = new Vector2[GridColumns + 1, GridRows + 1];
        Vector2[,] uvPoints = new Vector2[GridColumns + 1, GridRows + 1];
        for (int r = 0; r <= GridRows; r++)
        {
            for (int c = 0; c <= GridColumns; c++)
            {
                float x = c * cellWidth;
                float y = r * cellHeight;
                if (c > 0 && c < GridColumns && r > 0 && r < GridRows)
                {
                    x += Random.Range(-cellWidth * GridJitterRatio, cellWidth * GridJitterRatio);
                    y += Random.Range(-cellHeight * GridJitterRatio, cellHeight * GridJitterRatio);
                }
                gridPoints[c, r] = new Vector2(x, y);
                uvPoints[c, r] = new Vector2(x / screenWidth, y / screenHeight);
            }
        }

        System.Collections.Generic.List<ShatterShard> shards = new System.Collections.Generic.List<ShatterShard>();

        for (int r = 0; r < GridRows; r++)
        {
            for (int c = 0; c < GridColumns; c++)
            {
                Vector2 bl = gridPoints[c, r];
                Vector2 br = gridPoints[c + 1, r];
                Vector2 tl = gridPoints[c, r + 1];
                Vector2 tr = gridPoints[c + 1, r + 1];

                Vector2 uvBL = uvPoints[c, r];
                Vector2 uvBR = uvPoints[c + 1, r];
                Vector2 uvTL = uvPoints[c, r + 1];
                Vector2 uvTR = uvPoints[c + 1, r + 1];

                bool splitRight = Random.value > 0.5f;

                Vector2[][] triVerts = new Vector2[2][];
                Vector2[][] triUvs = new Vector2[2][];

                if (splitRight)
                {
                    triVerts[0] = new Vector2[] { bl, br, tl };
                    triUvs[0] = new Vector2[] { uvBL, uvBR, uvTL };
                    triVerts[1] = new Vector2[] { br, tr, tl };
                    triUvs[1] = new Vector2[] { uvBR, uvTR, uvTL };
                }
                else
                {
                    triVerts[0] = new Vector2[] { bl, tr, tl };
                    triUvs[0] = new Vector2[] { uvBL, uvTR, uvTL };
                    triVerts[1] = new Vector2[] { bl, br, tr };
                    triUvs[1] = new Vector2[] { uvBL, uvBR, uvTR };
                }

                for (int i = 0; i < 2; i++)
                {
                    Vector2 centroid = (triVerts[i][0] + triVerts[i][1] + triVerts[i][2]) / 3f;

                    GameObject shardObject = new GameObject("ShatterShard", typeof(RectTransform), typeof(TriangleImage));
                    shardObject.transform.SetParent(shatterContainer.transform, false);

                    RectTransform shardRect = shardObject.GetComponent<RectTransform>();
                    shardRect.anchorMin = Vector2.zero;
                    shardRect.anchorMax = Vector2.zero;
                    shardRect.pivot = new Vector2(0.5f, 0.5f);
                    shardRect.anchoredPosition = centroid;
                    shardRect.sizeDelta = new Vector2(screenWidth, screenHeight);

                    TriangleImage graphic = shardObject.GetComponent<TriangleImage>();
                    graphic.texture = screenshotTexture;
                    graphic.raycastTarget = false;
                    for (int j = 0; j < 3; j++)
                    {
                        graphic.customVertices[j] = triVerts[i][j] - centroid;
                        graphic.customUvs[j] = triUvs[i][j];
                    }
                    graphic.SetAllDirty();

                    // 最初はヒビを入れない
                    shardRect.localScale = Vector3.one;

                    // ScreenCrackManagerの前兆ヒビから最も近い点を起爆点にする
                    Vector2 closestCrack = screenCenter;
                    float minDist = float.MaxValue;

                    if (ScreenCrackManager.Instance != null && ScreenCrackManager.Instance.CrackPoints.Count > 0)
                    {
                        foreach (Vector2 cp in ScreenCrackManager.Instance.CrackPoints)
                        {
                            // ScreenCrackManagerの座標は画面中心(0,0)なので、左下原点に変換
                            Vector2 crackScreenPos = cp + screenCenter;
                            float d = Vector2.Distance(centroid, crackScreenPos);
                            if (d < minDist)
                            {
                                minDist = d;
                                closestCrack = crackScreenPos;
                            }
                        }
                    }
                    else
                    {
                        minDist = Vector2.Distance(centroid, screenCenter);
                    }

                    // 最寄りのヒビから遠ざかるベクトル（放射状の爆風）
                    Vector2 dir = (centroid - closestCrack).normalized;
                    if (dir == Vector2.zero) dir = UnityEngine.Random.insideUnitCircle.normalized;
                    
                    // ヒビに近いほど吹き飛ぶ力が強い
                    float force = Mathf.Clamp(1f - (minDist / (screenWidth * 0.4f)), 0.2f, 1f) * UnityEngine.Random.Range(500f, 1500f);
                    
                    Vector2 initialVelocity = dir * force;
                    // 少し上にハネる成分を追加
                    initialVelocity.y += UnityEngine.Random.Range(300f, 700f);

                    Vector3 angularVel3D = new Vector3(
                        UnityEngine.Random.Range(-500f, 500f),
                        UnityEngine.Random.Range(-500f, 500f),
                        UnityEngine.Random.Range(-360f, 360f)
                    );

                    shards.Add(new ShatterShard
                    {
                        transform = shardRect,
                        triangleImage = graphic,
                        velocity = initialVelocity,
                        angularVelocity3D = angularVel3D,
                        nearestCrack = closestCrack,
                        distToCrack = minDist
                    });
                }
            }
        }

        // すでにゲーム中にヒビ（ScreenCrackManager）が入っているため、
        // 中心からの広がりではなく、画面全体が「ミシミシッ…」と限界を迎える演出に変更
        float crackDuration = 0.8f; // すでに割れているので、タメ時間は少し短めに
        float crackElapsed = 0f;

        while (crackElapsed < crackDuration)
        {
            crackElapsed += Time.deltaTime;
            float progress = crackElapsed / crackDuration;
            
            // 後半一気に限界を迎えるようにカーブをかける
            float baseCrackChance = Mathf.Pow(progress, 3f) * 0.5f;

            for (int i = 0; i < shards.Count; i++)
            {
                if (shards[i].transform.localScale.x > 0.99f) // まだヒビが入っていない
                {
                    // ヒビに近いほど早く割れる確率が高くなる
                    float distFactor = Mathf.Clamp01(1f - (shards[i].distToCrack / (screenWidth * 0.5f)));
                    float crackChance = baseCrackChance + (distFactor * progress * 0.8f);

                    if (UnityEngine.Random.value < crackChance)
                    {
                        shards[i].transform.localScale = new Vector3(0.98f, 0.98f, 1f);
                    }
                }
            }
            yield return null;
        }

        // 念のためすべて確実にヒビを入れる
        for (int i = 0; i < shards.Count; i++)
        {
            shards[i].transform.localScale = new Vector3(0.98f, 0.98f, 1f);
        }

        // ヒビ完成後、一瞬だけフリーズしてタメる
        float freezeTimer = 0.1f;
        while (freezeTimer > 0f)
        {
            freezeTimer -= Time.deltaTime;
            yield return null;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(TargetType.Bomb); 
        }

        // 白背景フラッシュを消す
        if (flashContainer != null)
        {
            Destroy(flashContainer);
        }

        // ヒビ（縮小）を元に戻す
        for (int i = 0; i < shards.Count; i++)
        {
            if (shards[i].transform != null)
            {
                shards[i].transform.localScale = Vector3.one;
            }
        }

        SceneManager.LoadScene(sceneName);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(sceneName);
        }

        // SceneManager.LoadSceneによる巨大なTime.deltaTimeスパイクを完全に無視するため、2フレーム待機します。
        yield return null;
        yield return null;

        const float Gravity = 2500f;
        const float FallDuration = 1.3f;
        const float SlowMoDuration = 0.2f;
        const float SlowMoTimeScale = 0.05f;
        const float FastDropTimeScale = 2.5f;

        float elapsedTime = 0f;

        while (elapsedTime < FallDuration)
        {
            // 動的なタイムスケール（緩急）
            float timeMult = (elapsedTime < SlowMoDuration) 
                ? SlowMoTimeScale 
                : Mathf.Lerp(SlowMoTimeScale, FastDropTimeScale, (elapsedTime - SlowMoDuration) / (FallDuration - SlowMoDuration));
            
            float dt = Time.deltaTime * timeMult;
            float progress = elapsedTime / FallDuration;
            
            for (int i = 0; i < shards.Count; i++)
            {
                if (shards[i].transform != null)
                {
                    shards[i].transform.anchoredPosition += shards[i].velocity * dt;
                    shards[i].velocity.y -= Gravity * dt;
                    
                    // 3Dでランダムに回転（タンブル）させる
                    shards[i].transform.Rotate(shards[i].angularVelocity3D * dt);

                    // --- ガラスらしい質感と反射（スペキュラ）の計算 ---
                    // ベースカラー：少し青みがかった暗めの色（反射した時に本来の明るさに戻るように）
                    Color glassBaseColor = new Color(0.6f, 0.8f, 0.95f, 0.9f);
                    
                    // 破片の現在の3D角度から、光を反射しているか（カメラを向いているか）を疑似計算
                    Vector3 euler = shards[i].transform.localEulerAngles;
                    float specX = Mathf.Abs(Mathf.Sin(euler.x * Mathf.Deg2Rad));
                    float specY = Mathf.Abs(Mathf.Cos(euler.y * Mathf.Deg2Rad));
                    float specular = specX * specY;
                    
                    // ハイライトを鋭くする（8乗カーブ）
                    specular = Mathf.Pow(specular, 8f);

                    // ベース色と完全な白（光の反射）をブレンド
                    Color finalColor = Color.Lerp(glassBaseColor, Color.white, specular);
                    
                    // 時間経過でフェードアウト
                    finalColor.a = finalColor.a * (1f - progress);
                    shards[i].triangleImage.color = finalColor;
                }
            }

            elapsedTime += Time.deltaTime; // 実時間ベースで進行
            yield return null;
        }

        Destroy(shatterContainer);
        Destroy(screenshotTexture);

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.blocksRaycasts = false;
        }
        isTransitioning = false;
    }
}

public class TriangleImage : UnityEngine.UI.RawImage
{
    public Vector2[] customVertices = new Vector2[3];
    public Vector2[] customUvs = new Vector2[3];

    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
    {
        vh.Clear();
        UIVertex vert = UIVertex.simpleVert;
        vert.color = this.color;

        for (int i = 0; i < 3; i++)
        {
            vert.position = customVertices[i];
            vert.uv0 = customUvs[i];
            vh.AddVert(vert);
        }

        vh.AddTriangle(0, 2, 1);
        vh.AddTriangle(0, 1, 2);
    }
}
