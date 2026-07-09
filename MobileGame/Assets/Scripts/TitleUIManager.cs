using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// タイトルシーンのUI描画、スタートボタン遷移、およびランキングボードの読み込み描画を管理するクラス
/// </summary>
public class TitleUIManager : MonoBehaviour
{
    private const int MaxLeaderboardEntries = 5;
    private const int RankOffset = 1;
    private const string LeaderboardHeader = "TOP 5 LEADERBOARD\n\n";
    private const string LeaderboardEntryFormat = "{0}. {1}\n    {2} pts  ({3})\n";
    private const string LeaderboardEmptyEntryFormat = "{0}. -----\n    0 pts  (--/--/--)\n";
    private const string GameSceneName = "Game";

    [SerializeField] private TextMeshProUGUI leaderboardText = default;

    /// <summary>
    /// UIが属するCanvasコンポーネントを取得します
    /// </summary>
    public Canvas Canvas => leaderboardText != null ? leaderboardText.canvas : null;

    /// <summary>
    /// 初期化処理。背景マネージャーの追加とランキングの更新を行います。
    /// </summary>
    private void Start()
    {
        // 背景の演出を行うコンポーネントをアタッチします
        gameObject.AddComponent<TitleBackgroundManager>();
        UpdateLeaderboardUI();
    }

    /// <summary>
    /// ローカルに保存されているランキングデータをロードしてUIに表示します
    /// </summary>
    private void UpdateLeaderboardUI()
    {


        // リーダーボードのテキストコンポーネントが設定されている場合のみ更新を実行します
        if (leaderboardText != null)
        {
            var entries = LeaderboardManager.GetTopScores();
            string text = LeaderboardHeader;

            // 上位のエントリをループ処理してテキストを生成します
            for (int i = 0; i < MaxLeaderboardEntries; i++)
            {
                // データが存在する場合はそのデータを、存在しない場合は空のデータを表示します
                if (i < entries.Count)
                {
                    text += string.Format(LeaderboardEntryFormat, i + RankOffset, entries[i].Name, entries[i].Score, entries[i].Date);
                }
                else
                {
                    text += string.Format(LeaderboardEmptyEntryFormat, i + RankOffset);
                }
            }
            leaderboardText.text = text;
        }
    }

    /// <summary>
    /// ゲームスタートボタン押下時にフェード遷移でメインゲームシーンへ移行します
    /// </summary>
    public void OnClickStart()
    {
        // トランジションマネージャーが存在する場合はフェード付きでシーンをロードし、ない場合は直接ロードします
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade(GameSceneName);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(GameSceneName);
        }
    }
}

/// <summary>
/// タイトル画面の背景を動的に生成し、浮遊するターゲットの演出を行うクラス
/// 既存のUIを隠さないよう、既存Canvasの最背面に配置します。
/// </summary>
public class TitleBackgroundManager : MonoBehaviour
{
    private const int DefaultTargetCount = 20;
    private const int BaseIndex = 0;
    private const int IndexOffset = 1;
    private const float MinTargetSize = 60f;
    private const float MaxTargetSize = 350f;
    private const float MinXPosition = -600f;
    private const float MaxXPosition = 600f;
    private const float MinYPosition = -1200f;
    private const float MaxYPosition = 1200f;
    private const float MinRotation = 0f;
    private const float MaxRotation = 360f;
    private const float MinFloatSpeed = 30f;
    private const float MaxFloatSpeed = 120f;
    private const float MinWobbleSpeed = 0.3f;
    private const float MaxWobbleSpeed = 1.5f;
    private const float MinWobbleAmount = 30f;
    private const float MaxWobbleAmount = 150f;
    private const float MinRotationSpeed = -45f;
    private const float MaxRotationSpeed = 45f;
    private const float MinTimeOffset = 0f;
    private const float MaxTimeOffset = 100f;
    private const float RespawnYThreshold = 1500f;
    private const float RespawnYPosition = -1500f;
    private const float AlphaTimeMultiplier = 0.5f;
    private const float BaseAlpha = 0.02f;
    private const float AlphaVariation = 0.06f;
    private const float ZeroAxisRotation = 0f;

    private const string DontDestroySceneName = "DontDestroyOnLoad";
    private const string BackgroundKeyword = "background";
    private const string BgKeyword = "bg";
    private const string BackgroundContainerName = "BackgroundContainer";
    private const string FloatingTargetPrefix = "FloatingTarget_";

    [SerializeField] private int targetCount = DefaultTargetCount;
    [SerializeField] private Color[] targetColors = new Color[] {
        new Color(0f, 0.8f, 1f, 0.05f),
        new Color(1f, 0.8f, 0f, 0.05f),
        new Color(0.2f, 1f, 0.5f, 0.05f),
        new Color(1f, 0.3f, 0.5f, 0.05f),
        new Color(1f, 0.5f, 0f, 0.05f),
        new Color(0.6f, 0.2f, 1f, 0.05f)
    };

    /// <summary>
    /// 浮遊するターゲットの状態を保持するデータクラス
    /// </summary>
    private class FloatingTarget
    {
        public RectTransform rect;
        public UnityEngine.UI.Image image;
        public float floatSpeed;
        public float wobbleSpeed;
        public float wobbleAmount;
        public float rotationSpeed;
        public float timeOffset;
    }

    private FloatingTarget[] targets;

    /// <summary>
    /// 背景ターゲットを生成する初期化処理
    /// </summary>
    private void Start()
    {
        // 既存のCanvasを取得し、元のUIが消えないように設定先を決定します
        TitleUIManager uiManager = GetComponent<TitleUIManager>();
        Canvas existingCanvas = uiManager != null ? uiManager.Canvas : null;

        // UIマネージャーからCanvasが取得できない場合はシーン内から検索します
        if (existingCanvas == null)
        {
            foreach (Canvas sceneCanvas in FindObjectsOfType<Canvas>())
            {
                if (sceneCanvas.gameObject.scene.name != DontDestroySceneName)
                {
                    existingCanvas = sceneCanvas;
                    break;
                }
            }
        }

        // Canvasが見つからない場合は処理を中断します
        if (existingCanvas == null) return;

        // 既存の背景パネルの後ろに描画されるよう、挿入先のインデックスを調整します
        int insertIndex = BaseIndex;
        for (int i = 0; i < existingCanvas.transform.childCount; i++)
        {
            Transform childTransform = existingCanvas.transform.GetChild(i);
            string nameLower = childTransform.name.ToLower();

            // 背景パネルを特定し、そのすぐ手前に描画されるようにインデックスを記録します
            if (nameLower.Contains(BackgroundKeyword) || nameLower.Contains(BgKeyword))
            {
                // 元の背景パネルは表示したままにします
                childTransform.gameObject.SetActive(true);
                insertIndex = i + IndexOffset; 
                break;
            }
        }

        // 背景用のコンテナを作成し、適切なインデックスに配置します
        GameObject backgroundContainer = new GameObject(BackgroundContainerName);
        backgroundContainer.transform.SetParent(existingCanvas.transform, false);
        backgroundContainer.transform.SetSiblingIndex(insertIndex);

        // 浮遊するターゲットを格納する配列を初期化します
        targets = new FloatingTarget[targetCount];

        // 指定された数だけ浮遊ターゲットを生成し、初期パラメータを設定します
        for (int i = 0; i < targetCount; i++)
        {
            GameObject targetObject = new GameObject(FloatingTargetPrefix + i);
            targetObject.transform.SetParent(backgroundContainer.transform, false);
            RectTransform targetRectTransform = targetObject.AddComponent<RectTransform>();

            // 大小さまざまなサイズをランダムに設定します
            float targetSize = Random.Range(MinTargetSize, MaxTargetSize);
            targetRectTransform.sizeDelta = new Vector2(targetSize, targetSize);

            // 初期位置をランダムに設定します
            targetRectTransform.anchoredPosition = new Vector2(
                Random.Range(MinXPosition, MaxXPosition),
                Random.Range(MinYPosition, MaxYPosition)
            );

            // 初期角度をランダムに設定します
            targetRectTransform.localEulerAngles = new Vector3(ZeroAxisRotation, ZeroAxisRotation, Random.Range(MinRotation, MaxRotation));

            UnityEngine.UI.Image targetImage = targetObject.AddComponent<UnityEngine.UI.Image>();
            targetImage.raycastTarget = false;
            targetImage.color = targetColors[Random.Range(BaseIndex, targetColors.Length)];

            // ターゲットごとの個別パラメータを保存します
            targets[i] = new FloatingTarget
            {
                rect = targetRectTransform,
                image = targetImage,
                floatSpeed = Random.Range(MinFloatSpeed, MaxFloatSpeed),
                wobbleSpeed = Random.Range(MinWobbleSpeed, MaxWobbleSpeed),
                wobbleAmount = Random.Range(MinWobbleAmount, MaxWobbleAmount),
                rotationSpeed = Random.Range(MinRotationSpeed, MaxRotationSpeed),
                timeOffset = Random.Range(MinTimeOffset, MaxTimeOffset)
            };
        }
    }

    /// <summary>
    /// 毎フレームの更新処理。浮遊ターゲットの位置と見た目を更新します。
    /// </summary>
    private void Update()
    {
        // ターゲット配列が未初期化または空の場合は処理を中断します
        if (targets == null || targets.Length == BaseIndex) return;

        // 画面遷移などでCanvasが破棄された直後のアクセスを防ぐためのチェックを行います
        if (targets[BaseIndex] == null || targets[BaseIndex].rect == null) return;

        float deltaTime = Time.deltaTime;
        float currentTime = Time.time;

        // 全てのターゲットに対して移動、回転、アルファ値の更新を適用します
        for (int i = 0; i < targets.Length; i++)
        {
            var floatingTarget = targets[i];

            // 上方向への移動を計算します
            Vector2 position = floatingTarget.rect.anchoredPosition;
            position.y += floatingTarget.floatSpeed * deltaTime;

            // X軸方向のゆらぎ（サイン波）を計算して適用します
            float wobble = Mathf.Sin((currentTime + floatingTarget.timeOffset) * floatingTarget.wobbleSpeed) * floatingTarget.wobbleAmount * deltaTime;
            position.x += wobble;

            // 画面上部へ抜けたら下から再出現するように位置をリセットします
            if (position.y > RespawnYThreshold)
            {
                position.y = RespawnYPosition;
                position.x = Random.Range(MinXPosition, MaxXPosition);
            }
            floatingTarget.rect.anchoredPosition = position;

            // ゆっくり回転させることで見た目に変化を与えます
            floatingTarget.rect.Rotate(ZeroAxisRotation, ZeroAxisRotation, floatingTarget.rotationSpeed * deltaTime);

            // アルファ値（透明度）をゆっくり明滅させてホログラム感を演出します
            float alphaValue = BaseAlpha + Mathf.Abs(Mathf.Sin((currentTime + floatingTarget.timeOffset) * AlphaTimeMultiplier)) * AlphaVariation;
            Color imageColor = floatingTarget.image.color;
            imageColor.a = alphaValue;
            floatingTarget.image.color = imageColor;
        }
    }
}
