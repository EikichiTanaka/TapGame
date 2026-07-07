using UnityEngine;
// ゲーム全体の進行状況（ステート）の管理と、各マネージャークラスの統合的な制御を行うクラス
public class GameDirector : MonoBehaviour
{
    private void Start()
    {
        gameObject.AddComponent<GameBackgroundManager>();

        if (ScreenCrackManager.Instance == null)
        {
            Canvas targetCanvas = null;
            foreach (Canvas c in FindObjectsOfType<Canvas>())
            {
                if (c.gameObject.scene.name != "DontDestroyOnLoad")
                {
                    targetCanvas = c;
                    break;
                }
            }

            if (targetCanvas != null)
            {
                GameObject crackManagerObj = new GameObject("ScreenCrackManager", typeof(RectTransform));
                crackManagerObj.transform.SetParent(targetCanvas.transform, false);
                
                // 画面全体に広げる
                RectTransform rt = crackManagerObj.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.sizeDelta = Vector2.zero;
                rt.anchoredPosition = Vector2.zero;
                
                crackManagerObj.AddComponent<ScreenCrackManager>();
            }
        }
    }



    [SerializeField] private TimeManager timeManager = default;



    [SerializeField] private ScoreManager scoreManager = default;



    [SerializeField] private TapTargetSpawner targetSpawner = default;



    public GameState CurrentState { get; private set; } = GameState.Countdown;



    private void Update()



    {



        // 試合中にタイムアップになった瞬間に終了処理をトリガー



        if (CurrentState == GameState.Playing && timeManager != null && timeManager.IsTimeUp)



        {



            FinishGame();



        }



    }



    // ゲームの進行ステートを変更し、ポーズ時はBGMにダッキング指示を送ります



    public void SetState(GameState newState)



    {



        CurrentState = newState;



        if (SoundManager.Instance != null)



        {



            SoundManager.Instance.SetBgmPausedState(newState == GameState.Paused);



        }



    }



    // 開始カウントダウン終了時にゲーム開始を宣言します



    public void StartGame()



    {



        SetState(GameState.Playing);



    }



    // タイムアップ時の終了処理。スコアをセーブしてリザルト画面に遷移します



    private void FinishGame()



    {



        SetState(GameState.Finished);



        if (targetSpawner != null)



        {



            targetSpawner.enabled = false;



        }



        if (scoreManager != null)



        {



            scoreManager.SaveScore();



        }



        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayTimeUpJingleAndStopBgm();
        }



        // トランジション演出遷移



        if (SceneTransitionManager.Instance != null)



        {



            // ゲーム終了時は、爽快感と緊迫感を両立する「画面割れ（グラスクラッシュ）」トランジションを使用します



            SceneTransitionManager.Instance.LoadSceneWithShatter("Result");



        }



        else



        {



            UnityEngine.SceneManagement.SceneManager.LoadScene("Result");



        }



    }



}
// ゲーム画面の動的かつインタラクティブな背景演出を管理するクラス
// タップに反応する波紋（ダイヤ型）や、3層のパララックス（多重スクロール）によるスピードラインパーティクルを生成します。
public class GameBackgroundManager : MonoBehaviour
{
    private class ParticleLine
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float baseSpeed;
        public float baseAlpha;
        public float y;
        public float x;
    }

    private class TapRipple
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float timer;
        public float duration;
        public float targetScale;
    }

    private class TapSpark
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public Vector2 velocity;
        public float timer;
        public float duration;
        public float baseAlpha;
    }

    private System.Collections.Generic.List<ParticleLine> particles = new System.Collections.Generic.List<ParticleLine>();
    private System.Collections.Generic.List<TapRipple> ripples = new System.Collections.Generic.List<TapRipple>();
    private System.Collections.Generic.List<TapSpark> sparks = new System.Collections.Generic.List<TapSpark>();

    private ScoreManager scoreManager;
    private RectTransform containerRect;
    private Canvas mainCanvas;
    private Color currentColor = new Color(0f, 0.8f, 1f, 0.05f); // 初期カラーのベース
    private float currentSpeedMultiplier = 1f; // 現在の慣性スピード倍率

    private void Start()
    {
        foreach (Canvas c in FindObjectsOfType<Canvas>())
        {
            if (c.gameObject.scene.name != "DontDestroyOnLoad")
            {
                mainCanvas = c;
                break;
            }
        }
        if (mainCanvas == null) return;

        scoreManager = FindObjectOfType<ScoreManager>();

        // BackgroundPanelの描画順（インデックス）を取得し、その手前に差し込む
        int insertIndex = 0;
        for (int i = 0; i < mainCanvas.transform.childCount; i++)
        {
            Transform child = mainCanvas.transform.GetChild(i);
            if (child.name.Contains("BackgroundPanel"))
            {
                insertIndex = i + 1;
                break;
            }
        }

        // 背景用のコンテナを作成し、Canvasの背景パネル直上に配置
        GameObject bgContainer = new GameObject("GameBackgroundContainer");
        bgContainer.transform.SetParent(mainCanvas.transform, false);
        bgContainer.transform.SetSiblingIndex(insertIndex);
        containerRect = bgContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = Vector2.zero;
        containerRect.anchorMax = Vector2.one;
        containerRect.offsetMin = Vector2.zero;
        containerRect.offsetMax = Vector2.zero;

        // 3層のパララックス（多重スクロール）で計45本のパーティクルを生成
        // 1. 奥のレイヤー（15本：細い、短い、遅い、暗い）
        for (int i = 0; i < 15; i++)
        {
            CreateParticle(bgContainer.transform, Random.Range(1f, 2.5f), Random.Range(20f, 60f), Random.Range(60f, 150f), 0.02f);
        }
        // 2. 中間のレイヤー（20本：普通、普通、中速、普通）
        for (int i = 0; i < 20; i++)
        {
            CreateParticle(bgContainer.transform, Random.Range(3f, 5f), Random.Range(70f, 150f), Random.Range(180f, 320f), 0.05f);
        }
        // 3. 手前のレイヤー（10本：太い、長い、高速、明るい）
        for (int i = 0; i < 10; i++)
        {
            CreateParticle(bgContainer.transform, Random.Range(6f, 9f), Random.Range(180f, 280f), Random.Range(380f, 550f), 0.08f);
        }
    }

    private void CreateParticle(Transform parent, float width, float height, float speed, float alpha)
    {
        GameObject pObj = new GameObject("ParticleLine");
        pObj.transform.SetParent(parent, false);
        RectTransform rect = pObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(width, height);

        float startX = Random.Range(-540f, 540f);
        float startY = Random.Range(-1050f, 1050f);
        rect.anchoredPosition = new Vector2(startX, startY);

        UnityEngine.UI.Image img = pObj.AddComponent<UnityEngine.UI.Image>();
        img.raycastTarget = false;

        Color initColor = currentColor;
        initColor.a = alpha;
        img.color = initColor;

        particles.Add(new ParticleLine
        {
            rect = rect,
            image = img,
            baseSpeed = speed,
            baseAlpha = alpha,
            x = startX,
            y = startY
        });
    }

    private void Update()
    {
        if (containerRect == null) return;

        float dt = Time.deltaTime;

        // コンボ数やFever状態に応じて背景のスピードとカラーを動的に変化させる
        float targetSpeedMultiplier = 1f;
        Color targetColor = new Color(0f, 0.8f, 1f, 0.05f); // 0-4コンボ: シアン

        bool isFever = FeverManager.Instance != null && FeverManager.Instance.IsFeverActive;
        int combo = scoreManager != null ? scoreManager.CurrentCombo : 0;

        if (isFever)
        {
            targetSpeedMultiplier = 3.5f;
            targetColor = new Color(1f, 0.5f, 0f, 0.12f); // Fever: ゴールド
        }
        else if (combo >= 15)
        {
            targetSpeedMultiplier = 2.2f;
            targetColor = new Color(1f, 0f, 0.6f, 0.08f); // 15コンボ以上: マゼンタ
        }
        else if (combo >= 5)
        {
            targetSpeedMultiplier = 1.5f;
            targetColor = new Color(0.6f, 0f, 1f, 0.06f); // 5-14コンボ: パープル
        }

        // 加減速に慣性を加える（加速は鋭く、減速は余韻を残してゆっくりと）
        float lerpRate = (targetSpeedMultiplier > currentSpeedMultiplier) ? 8f : 2f;
        currentSpeedMultiplier = Mathf.Lerp(currentSpeedMultiplier, targetSpeedMultiplier, dt * lerpRate);

        // スピードに応じて縦方向にストレッチ（モーションブラー効果）をかける
        float stretchFactor = Mathf.Lerp(1f, 1.8f, (currentSpeedMultiplier - 1f) / 2.5f);

        // カラーを滑らかに補間
        currentColor = Color.Lerp(currentColor, targetColor, dt * 5f);

        // パーティクルの上昇移動処理
        foreach (var p in particles)
        {
            p.y += p.baseSpeed * currentSpeedMultiplier * dt;
            if (p.y > 1050f)
            {
                p.y = -1050f;
                p.x = Random.Range(-540f, 540f);
            }
            p.rect.anchoredPosition = new Vector2(p.x, p.y);
            
            // UI再構築を避けるため、sizeDeltaではなくlocalScaleを変更（超軽量）
            p.rect.localScale = new Vector3(1f, stretchFactor, 1f);

            // ベースの不透明度を活かしたまま、全体の色合いとFever時の明るさスケールを反映
            Color c = currentColor;
            c.a = p.baseAlpha * (currentColor.a / 0.05f);
            p.image.color = c;
        }

        // タップ時の背景波紋（インタラクション）
        if (UnityEngine.Input.GetMouseButtonDown(0))
        {
            Vector2 localPos;
            Camera cam = mainCanvas != null ? mainCanvas.worldCamera : null;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRect, UnityEngine.Input.mousePosition, cam, out localPos))
            {
                SpawnTapRipple(localPos);
            }
        }

        // 波紋のアニメーションとフェードアウト
        for (int i = ripples.Count - 1; i >= 0; i--)
        {
            var r = ripples[i];
            r.timer += dt;
            float progress = r.timer / r.duration;

            if (progress >= 1f)
            {
                Destroy(r.rect.gameObject);
                ripples.RemoveAt(i);
            }
            else
            {
                float scale = Mathf.Lerp(0.1f, r.targetScale, progress);
                r.rect.localScale = new Vector3(scale, scale, 1f);

                Color c = r.image.color;
                c.a = Mathf.Lerp(0.15f, 0f, progress);
                r.image.color = c;
            }
        }

        // 火花（スパーク）のアニメーションと移動
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            var s = sparks[i];
            s.timer += dt;
            float progress = s.timer / s.duration;

            if (progress >= 1f)
            {
                Destroy(s.rect.gameObject);
                sparks.RemoveAt(i);
            }
            else
            {
                // 放射移動
                s.rect.anchoredPosition += s.velocity * dt;
                
                // 収縮
                float scale = Mathf.Lerp(1.0f, 0.1f, progress);
                s.rect.localScale = new Vector3(scale, scale, 1f);

                // 急速フェード
                Color c = s.image.color;
                c.a = Mathf.Lerp(s.baseAlpha, 0f, progress);
                s.image.color = c;
            }
        }
    }

    private void SpawnTapRipple(Vector2 pos)
    {
        GameObject rObj = new GameObject("TapRipple");
        rObj.transform.SetParent(containerRect, false);
        RectTransform rect = rObj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(120f, 120f);
        rect.localEulerAngles = new Vector3(0f, 0f, 45f); // 45度傾けて綺麗なダイヤ型にする

        UnityEngine.UI.Image img = rObj.AddComponent<UnityEngine.UI.Image>();
        img.raycastTarget = false;

        // タップされた瞬間の背景色に合わせたフェードダイヤ
        Color rippleColor = currentColor;
        rippleColor.a = 0.15f;
        img.color = rippleColor;

        ripples.Add(new TapRipple
        {
            rect = rect,
            image = img,
            timer = 0f,
            duration = 0.4f,
            targetScale = Random.Range(3f, 4.5f)
        });

        // タップ位置から6個の極小スパークを射出して飛び散らせる
        for (int i = 0; i < 6; i++)
        {
            GameObject sObj = new GameObject("TapSpark");
            sObj.transform.SetParent(containerRect, false);
            RectTransform sRect = sObj.AddComponent<RectTransform>();
            sRect.anchoredPosition = pos;
            
            float size = Random.Range(6f, 12f);
            sRect.sizeDelta = new Vector2(size, size);
            sRect.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, 90f));

            UnityEngine.UI.Image sImg = sObj.AddComponent<UnityEngine.UI.Image>();
            sImg.raycastTarget = false;
            
            Color sparkColor = currentColor;
            sparkColor.a = 0.25f; // 少しクッキリ表示
            sImg.color = sparkColor;

            // 放射状の方向と速度を設定
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(100f, 300f);
            Vector2 velocity = new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed);

            sparks.Add(new TapSpark
            {
                rect = sRect,
                image = sImg,
                velocity = velocity,
                timer = 0f,
                duration = Random.Range(0.25f, 0.4f),
                baseAlpha = 0.25f
            });
        }
    }
}

