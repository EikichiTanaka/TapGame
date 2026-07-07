using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Collections.Generic;

public class AutoSetupGame : EditorWindow
{
    [MenuItem("Tools/Setup Mini Game")]
    public static void SetupGame()
    {
        if (!EditorUtility.DisplayDialog("ゲームの自動作成", 
            "本格版のアーキテクチャでシーンとプレハブを自動生成します。\n(既存の同名ファイルは上書きされます)", 
            "作成する", "キャンセル"))
        {
            return;
        }

        // フォルダの作成
        CreateDirectoryIfNotExists("Assets/Scenes");
        CreateDirectoryIfNotExists("Assets/Prefabs");

        // 的（ターゲット）のプレハブを作成する
        GameObject targetPrefab = CreateTapTargetPrefab("Assets/Prefabs/TapTargetPrefab.prefab");
        GameObject floatingTextPrefab = CreateFloatingTextPrefab("Assets/Prefabs/FloatingTextPrefab.prefab");
        GameObject tapEffectPrefab = CreateTapEffectPrefab("Assets/Prefabs/TapEffectPrefab.prefab");

        string titleScenePath = "Assets/Scenes/Title.unity";
        string gameScenePath = "Assets/Scenes/Game.unity";
        string resultScenePath = "Assets/Scenes/Result.unity";

        // 各シーンの作成
        CreateTitleScene(titleScenePath);
        CreateGameScene(gameScenePath, targetPrefab, floatingTextPrefab, tapEffectPrefab);
        CreateResultScene(resultScenePath);

        // Build Settingsへの追加
        RegisterScenesToBuildSettings(new string[] { titleScenePath, gameScenePath, resultScenePath });

        // Titleシーンを開く
        EditorSceneManager.OpenScene(titleScenePath);

        EditorUtility.DisplayDialog("完了", "本格版ゲームの自動セットアップが完了しました！\nまずはTitleシーンから再生してみてください。", "閉じる");
    }

    private static void CreateDirectoryIfNotExists(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
            AssetDatabase.Refresh();
        }
    }

    private static GameObject CreateTapTargetPrefab(string path)
    {
        // 親オブジェクト（Button, TapTarget, CircleCollider2Dをアタッチ）
        GameObject prefabObj = new GameObject("TapTargetPrefab", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(TapTarget), typeof(CircleCollider2D));
        
        RectTransform rect = prefabObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(150, 150); // タップしやすい大きめのサイズ

        CircleCollider2D col = prefabObj.GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.radius = 75f;
            col.isTrigger = false;
        }

        // Knobスプライト（円形）を取得
        Sprite knobSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

        // 1. 外枠 (Outer Ring)
        Image outerImage = prefabObj.GetComponent<Image>();
        if (knobSprite != null)
        {
            outerImage.sprite = knobSprite;
        }
        outerImage.color = new Color(1f, 0.2f, 0.2f, 1f); // 鮮やかな赤
        outerImage.raycastTarget = true;

        // 2. 内枠 (Inner Ring)
        GameObject innerRing = new GameObject("InnerRing", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        innerRing.transform.SetParent(prefabObj.transform, false);
        RectTransform innerRect = innerRing.GetComponent<RectTransform>();
        innerRect.anchorMin = new Vector2(0.15f, 0.15f);
        innerRect.anchorMax = new Vector2(0.85f, 0.85f);
        innerRect.sizeDelta = Vector2.zero;

        Image innerImage = innerRing.GetComponent<Image>();
        if (knobSprite != null)
        {
            innerImage.sprite = knobSprite;
        }
        innerImage.color = Color.white;
        innerImage.raycastTarget = false; // 親のButtonでタップ検知させるため無効化

        // 3. 中心点 (Center Dot)
        GameObject centerDot = new GameObject("CenterDot", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        centerDot.transform.SetParent(prefabObj.transform, false);
        RectTransform centerRect = centerDot.GetComponent<RectTransform>();
        centerRect.anchorMin = new Vector2(0.4f, 0.4f);
        centerRect.anchorMax = new Vector2(0.6f, 0.6f);
        centerRect.sizeDelta = Vector2.zero;

        Image centerImage = centerDot.GetComponent<Image>();
        if (knobSprite != null)
        {
            centerImage.sprite = knobSprite;
        }
        centerImage.color = new Color(1f, 0.2f, 0.2f, 1f); // 鮮やかな赤
        centerImage.raycastTarget = false; // 親のButtonでタップ検知させるため無効化

        // ボタンの色の設定（押した時に少し暗くなる）
        Button btn = prefabObj.GetComponent<Button>();
        btn.targetGraphic = outerImage;
        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        btn.colors = colors;

        // プレハブとして保存
        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(prefabObj, path);
        DestroyImmediate(prefabObj);

        return savedPrefab;
    }

    private static void CreateTransitionManager()
    {
        // 遷移・フェード管理オブジェクトの作成
        GameObject managerObj = new GameObject("SceneTransitionManager");
        SceneTransitionManager transitionManager = managerObj.AddComponent<SceneTransitionManager>();

        // フェード演出用Canvas
        GameObject canvasObj = new GameObject("FadeCanvas");
        canvasObj.transform.SetParent(managerObj.transform);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // 最前面に表示する
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // フェード用黒画像
        GameObject blackImageObj = new GameObject("FadeImage");
        blackImageObj.transform.SetParent(canvasObj.transform, false);
        Image fadeImage = blackImageObj.AddComponent<Image>();
        fadeImage.color = new Color(0, 0, 0, 0); // 初期は透明

        RectTransform rect = fadeImage.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        // CanvasGroupを追加（これのアルファ値でフェードアウト/インを表現）
        CanvasGroup canvasGroup = fadeImage.gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        // privateフィールドにリフレクション/シリアライズプロパティで設定
        SerializedObject so = new SerializedObject(transitionManager);
        SerializedProperty sp = so.FindProperty("fadeCanvasGroup");
        sp.objectReferenceValue = canvasGroup;
        so.ApplyModifiedProperties();
    }

    private static void CreateTitleScene(string path)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // トランジションマネージャーをタイトルシーンで生成（DontDestroyOnLoadでゲーム全体に残る）
        CreateTransitionManager();

        // SoundManagerをタイトルシーンで生成（DontDestroyOnLoadでゲーム全体に残る）
        GameObject soundManagerObj = new GameObject("SoundManager", typeof(SoundManager));

        GameObject canvasObj = CreateCanvas();

        // タイトルテキスト
        CreateText(canvasObj.transform, "TitleText", "TOUCH TARGET 30", new Vector2(0, 450), new Vector2(900, 200), 90, new Color(0f, 1f, 0.9f), true);

        // サブタイトルテキスト
        CreateText(canvasObj.transform, "SubTitleText", "TAP THE TARGETS BEFORE TIME RUNS OUT!", new Vector2(0, 300), new Vector2(900, 100), 32, Color.white, false);

        // リーダーボードテキスト
        TextMeshProUGUI leaderboardText = CreateText(canvasObj.transform, "LeaderboardText", "", new Vector2(0, -60), new Vector2(850, 450), 30, Color.white, false);

        // スタートボタン (位置を下方にスライド)
        GameObject buttonObj = CreateButton(canvasObj.transform, "START", new Vector2(400, 120), new Vector2(0, -380), new Color(0f, 0.5f, 1f));
        Button button = buttonObj.GetComponent<Button>();

        // UI Managerの作成
        GameObject managerObj = new GameObject("UIManager");
        TitleUIManager uiManager = managerObj.AddComponent<TitleUIManager>();

        SetSerializedProperty(uiManager, "leaderboardText", leaderboardText);

        // OnClickの紐づけ
        UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, uiManager.OnClickStart);

        EditorSceneManager.SaveScene(scene, path);
    }

    private static void CreateGameScene(string path, GameObject targetPrefab, GameObject floatingTextPrefab, GameObject tapEffectPrefab)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject canvasObj = CreateCanvas();

        // ミスタップ用パネルを最背面に配置（的やUIより奥）
        GameObject missPanelObj = new GameObject("BackgroundTouchPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        missPanelObj.transform.SetParent(canvasObj.transform, false);
        RectTransform missRect = missPanelObj.GetComponent<RectTransform>();
        missRect.anchorMin = Vector2.zero;
        missRect.anchorMax = Vector2.one;
        missRect.sizeDelta = Vector2.zero;
        Image missImage = missPanelObj.GetComponent<Image>();
        missImage.color = new Color(0f, 0f, 0f, 0f);
        Button missButton = missPanelObj.GetComponent<Button>();
        missButton.transition = Selectable.Transition.None;

        // ヘッダーパネル
        GameObject headerPanel = new GameObject("HeaderPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        headerPanel.transform.SetParent(canvasObj.transform, false);
        
        RectTransform headerRect = headerPanel.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.anchoredPosition = new Vector2(0f, -50f); // 上部から少し余白をとる
        headerRect.sizeDelta = new Vector2(-100f, 200f); // 左右に少し余白をとる

        Image headerImage = headerPanel.GetComponent<Image>();
        Sprite bgSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        if (bgSprite != null)
        {
            headerImage.sprite = bgSprite;
            headerImage.type = Image.Type.Sliced;
        }
        headerImage.color = new Color(0.12f, 0.14f, 0.22f, 0.85f); // 半透明ダークブルー

        Shadow headerShadow = headerPanel.AddComponent<Shadow>();
        headerShadow.effectColor = new Color(0f, 0f, 0f, 0.3f);
        headerShadow.effectDistance = new Vector2(0f, -4f);

        // タイム表示テキスト (ヘッダー内の左)
        TextMeshProUGUI timeText = CreateText(headerPanel.transform, "TimerText", "TIME: 30.0", new Vector2(-220, 0), new Vector2(400, 100), 55, new Color(1f, 0.85f, 0f), true);
        
        // スコア表示テキスト (ヘッダー内の右)
        TextMeshProUGUI scoreText = CreateText(headerPanel.transform, "ScoreText", "SCORE: 0", new Vector2(220, 0), new Vector2(400, 100), 55, new Color(0f, 1f, 0.9f), true);

        // スコアテキストのJuiceを追加
        ScoreTextJuicer juicer = scoreText.gameObject.AddComponent<ScoreTextJuicer>();

        // コンボ表示テキスト
        TextMeshProUGUI comboText = CreateText(canvasObj.transform, "ComboText", "", new Vector2(0, 300), new Vector2(600, 100), 60, new Color(1f, 0.6f, 0f), true);

        // カウントダウン表示テキスト
        TextMeshProUGUI countdownText = CreateText(canvasObj.transform, "CountdownText", "", new Vector2(0, 0), new Vector2(600, 300), 120, new Color(1f, 0.85f, 0f), true);

        // 的の生成エリア（ヘッダーより下の余白。画面の端から少しマージンをとる）
        GameObject spawnAreaObj = new GameObject("SpawnArea", typeof(RectTransform));
        spawnAreaObj.transform.SetParent(canvasObj.transform, false);
        RectTransform spawnAreaRect = spawnAreaObj.GetComponent<RectTransform>();
        spawnAreaRect.anchorMin = new Vector2(0.08f, 0.05f);
        spawnAreaRect.anchorMax = new Vector2(0.92f, 0.8f);
        spawnAreaRect.sizeDelta = Vector2.zero;
        spawnAreaRect.anchoredPosition = Vector2.zero;

        // 画面シェイク用のShakerを追加
        ScreenShaker shaker = spawnAreaObj.AddComponent<ScreenShaker>();

        // 壁コライダ（EdgeCollider2D）を追加してパーティクルを閉じ込める
        EdgeCollider2D wallCollider = spawnAreaObj.AddComponent<EdgeCollider2D>();
        if (wallCollider != null)
        {
            float halfW = 907.2f / 2f;
            float halfH = 1440f / 2f;
            wallCollider.points = new Vector2[]
            {
                new Vector2(-halfW, -halfH),
                new Vector2(-halfW, halfH),
                new Vector2(halfW, halfH),
                new Vector2(halfW, -halfH),
                new Vector2(-halfW, -halfH)
            };
        }

        // ポーズボタン
        GameObject pauseBtnObj = CreateButton(canvasObj.transform, "II", new Vector2(100, 100), new Vector2(450, 850), new Color(0.2f, 0.2f, 0.25f));
        Button pauseButton = pauseBtnObj.GetComponent<Button>();

        // ポーズ画面パネル
        GameObject pausePanelObj = new GameObject("PausePanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        pausePanelObj.transform.SetParent(canvasObj.transform, false);
        RectTransform pausePanelRect = pausePanelObj.GetComponent<RectTransform>();
        pausePanelRect.anchorMin = Vector2.zero;
        pausePanelRect.anchorMax = Vector2.one;
        pausePanelRect.sizeDelta = Vector2.zero;
        Image pausePanelImage = pausePanelObj.GetComponent<Image>();
        pausePanelImage.color = new Color(0f, 0f, 0f, 0.85f); // 半透明黒

        // ポーズタイトルテキスト
        CreateText(pausePanelObj.transform, "PauseTitle", "PAUSED", new Vector2(0, 250), new Vector2(600, 120), 80, new Color(1f, 0.85f, 0f), true);

        // 再開ボタン
        GameObject resumeBtnObj = CreateButton(pausePanelObj.transform, "RESUME", new Vector2(350, 100), new Vector2(0, 50), new Color(0.1f, 0.6f, 0.3f));
        Button resumeButton = resumeBtnObj.GetComponent<Button>();

        // 中断して戻るボタン
        GameObject quitBtnObj = CreateButton(pausePanelObj.transform, "QUIT GAME", new Vector2(350, 100), new Vector2(0, -90), new Color(0.7f, 0.2f, 0.2f));
        Button quitButton = quitBtnObj.GetComponent<Button>();

        // Managersの作成
        GameObject gameSystemObj = new GameObject("GameSystem");
        TimeManager timeManager = gameSystemObj.AddComponent<TimeManager>();
        ScoreManager scoreManager = gameSystemObj.AddComponent<ScoreManager>();
        TapTargetSpawner spawner = gameSystemObj.AddComponent<TapTargetSpawner>();
        GameDirector director = gameSystemObj.AddComponent<GameDirector>();
        FeverManager feverManager = gameSystemObj.AddComponent<FeverManager>();
        FeedbackManager feedbackManager = gameSystemObj.AddComponent<FeedbackManager>();
        CountdownManager countdownManager = gameSystemObj.AddComponent<CountdownManager>();
        PauseManager pauseManager = gameSystemObj.AddComponent<PauseManager>();

        Image bgImage = canvasObj.transform.Find("BackgroundPanel").GetComponent<Image>();

        UnityEditor.Events.UnityEventTools.AddPersistentListener(missButton.onClick, scoreManager.MissTap);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(pauseButton.onClick, pauseManager.PauseGame);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(resumeButton.onClick, pauseManager.ResumeGame);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(quitButton.onClick, pauseManager.QuitGame);

        // プロパティの紐づけ
        SetSerializedProperty(timeManager, "timeText", timeText);
        SetSerializedProperty(timeManager, "gameDirector", director);

        SetSerializedProperty(scoreManager, "scoreText", scoreText);
        SetSerializedProperty(scoreManager, "comboText", comboText);
        SetSerializedProperty(scoreManager, "scoreTextJuicer", juicer);
        
        SetSerializedProperty(spawner, "targetPrefab", targetPrefab);
        SetSerializedProperty(spawner, "scoreManager", scoreManager);
        SetSerializedProperty(spawner, "timeManager", timeManager);
        SetSerializedProperty(spawner, "gameDirector", director);
        SetSerializedProperty(spawner, "spawnArea", spawnAreaRect);

        SetSerializedProperty(director, "timeManager", timeManager);
        SetSerializedProperty(director, "scoreManager", scoreManager);
        SetSerializedProperty(director, "targetSpawner", spawner);

        SetSerializedProperty(feverManager, "backgroundImage", bgImage);

        SetSerializedProperty(feedbackManager, "floatingTextPrefab", floatingTextPrefab);
        SetSerializedProperty(feedbackManager, "canvasTransform", canvasObj.GetComponent<RectTransform>());

        SetSerializedProperty(countdownManager, "countdownText", countdownText);
        SetSerializedProperty(countdownManager, "gameDirector", director);

        SetSerializedProperty(pauseManager, "pausePanel", pausePanelObj);
        SetSerializedProperty(pauseManager, "gameDirector", director);

        EditorSceneManager.SaveScene(scene, path);
    }

    private static void CreateResultScene(string path)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject canvasObj = CreateCanvas();

        // Score board panel
        GameObject boardPanel = new GameObject("ScoreBoardPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        boardPanel.transform.SetParent(canvasObj.transform, false);
        
        RectTransform boardRect = boardPanel.GetComponent<RectTransform>();
        boardRect.anchoredPosition = new Vector2(0f, 150f);
        boardRect.sizeDelta = new Vector2(850f, 550f);

        Image boardImage = boardPanel.GetComponent<Image>();
        Sprite bgSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        if (bgSprite != null)
        {
            boardImage.sprite = bgSprite;
            boardImage.type = Image.Type.Sliced;
        }
        boardImage.color = new Color(0.12f, 0.14f, 0.22f, 0.85f); // Semi-transparent dark blue

        Shadow boardShadow = boardPanel.AddComponent<Shadow>();
        boardShadow.effectColor = new Color(0f, 0f, 0f, 0.4f);
        boardShadow.effectDistance = new Vector2(0f, -4f);

        // Score texts
        TextMeshProUGUI scoreText = CreateText(boardPanel.transform, "ScoreText", "SCORE: 0", new Vector2(0, 180), new Vector2(700, 120), 75, new Color(1f, 0.84f, 0f), true);
        TextMeshProUGUI highScoreText = CreateText(boardPanel.transform, "HighScoreText", "HIGH SCORE: 0", new Vector2(0, 90), new Vector2(700, 80), 40, Color.white, false);

        // Stats text (left aligned)
        TextMeshProUGUI statsText = CreateText(boardPanel.transform, "StatsText", "TOTAL TAPS: 0\nTHEORETICAL TAPS: 0\nACCURACY: 0.0%", new Vector2(-200, -110), new Vector2(400, 220), 30, Color.white, false);
        statsText.alignment = TextAlignmentOptions.Left;

        // Leaderboard text (right aligned)
        TextMeshProUGUI leaderboardText = CreateText(boardPanel.transform, "LeaderboardText", "", new Vector2(200, -110), new Vector2(400, 220), 24, Color.white, false);
        leaderboardText.alignment = TextAlignmentOptions.Left;

        // Buttons
        GameObject retryButtonObj = CreateButton(canvasObj.transform, "RETRY", new Vector2(400, 110), new Vector2(0, -250), new Color(0f, 0.8f, 0.4f));
        Button retryButton = retryButtonObj.GetComponent<Button>();

        GameObject backButtonObj = CreateButton(canvasObj.transform, "BACK TO TITLE", new Vector2(450, 100), new Vector2(0, -400), new Color(0.25f, 0.35f, 0.5f));
        Button backButton = backButtonObj.GetComponent<Button>();

        // Name Input Panel (Popup Overlay)
        GameObject nameInputPanelObj = new GameObject("NameInputPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        nameInputPanelObj.transform.SetParent(canvasObj.transform, false);
        RectTransform nameInputRect = nameInputPanelObj.GetComponent<RectTransform>();
        nameInputRect.anchoredPosition = Vector2.zero;
        nameInputRect.sizeDelta = new Vector2(650f, 450f);
        Image nameInputImage = nameInputPanelObj.GetComponent<Image>();
        nameInputImage.color = new Color(0.12f, 0.14f, 0.22f, 0.98f);
        
        Shadow nameInputShadow = nameInputPanelObj.AddComponent<Shadow>();
        nameInputShadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        nameInputShadow.effectDistance = new Vector2(6f, -6f);

        CreateText(nameInputPanelObj.transform, "TitleText", "NEW HIGH SCORE!", new Vector2(0, 140), new Vector2(600, 60), 36, new Color(1f, 0.84f, 0f), true);

        // Input Field
        TMP_InputField inputField = CreateInputField(nameInputPanelObj.transform, new Vector2(400, 80), new Vector2(0, 20));

        // Submit Button
        GameObject submitBtnObj = CreateButton(nameInputPanelObj.transform, "SUBMIT", new Vector2(250, 70), new Vector2(0, -110), new Color(0f, 0.7f, 0.3f));
        Button submitButton = submitBtnObj.GetComponent<Button>();

        // UI Manager
        GameObject managerObj = new GameObject("UIManager");
        ResultUIManager uiManager = managerObj.AddComponent<ResultUIManager>();

        SetSerializedProperty(uiManager, "scoreText", scoreText);
        SetSerializedProperty(uiManager, "highScoreText", highScoreText);
        SetSerializedProperty(uiManager, "statsText", statsText);
        SetSerializedProperty(uiManager, "leaderboardText", leaderboardText);
        SetSerializedProperty(uiManager, "nameInputPanel", nameInputPanelObj);
        SetSerializedProperty(uiManager, "nameInputField", inputField);
        SetSerializedProperty(uiManager, "submitButton", submitButton);
        SetSerializedProperty(uiManager, "retryButton", retryButton);
        SetSerializedProperty(uiManager, "backButton", backButton);

        // Button OnClick events
        UnityEditor.Events.UnityEventTools.AddPersistentListener(retryButton.onClick, uiManager.OnClickRetry);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(backButton.onClick, uiManager.OnClickBackToTitle);

        EditorSceneManager.SaveScene(scene, path);
    }

    private static void SetSerializedProperty(Object target, string propertyName, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty sp = so.FindProperty(propertyName);
        if (sp != null)
        {
            sp.objectReferenceValue = value;
            so.ApplyModifiedProperties();
        }
        else
        {
            Debug.LogWarning($"Property {propertyName} not found on {target.name}");
        }
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string text, Vector2 position, Vector2 size, float fontSize, Color textColor, bool isBold = false)
    {
        GameObject textObj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(parent, false);
        
        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI tmpText = textObj.GetComponent<TextMeshProUGUI>();

        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/RocknRollOne-Regular SDF.asset");
        if (fontAsset != null)
        {
            tmpText.font = fontAsset;
        }

        tmpText.text = text;
        tmpText.fontSize = fontSize;
        tmpText.color = textColor;
        if (isBold)
        {
            tmpText.fontStyle = FontStyles.Bold;
        }
        tmpText.alignment = TextAlignmentOptions.Center;

        // アウトラインを設定して視認性を劇的に向上
        tmpText.outlineWidth = 0.2f;
        tmpText.outlineColor = Color.black;

        return tmpText;
    }

    private static GameObject CreateCanvas()
    {
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            mainCam = GameObject.FindWithTag("MainCamera")?.GetComponent<Camera>();
        }
        if (mainCam != null)
        {
            canvas.worldCamera = mainCam;
        }
        canvas.planeDistance = 100f;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); // 縦向きモバイル想定
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 背景用パネル（ダークネイビー）
        GameObject bgObj = new GameObject("BackgroundPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgObj.transform.SetParent(canvasObj.transform, false);
        
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        Image bgImage = bgObj.GetComponent<Image>();
        bgImage.color = new Color(0.047f, 0.051f, 0.078f, 1f); // #0C0D14

        // Unityのビルトイン背景スプライトがある場合はそれを適用
        Sprite bgSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        if (bgSprite != null)
        {
            bgImage.sprite = bgSprite;
            bgImage.type = Image.Type.Sliced;
            // 少し明るいトーンにしてグラデーションを活かす
            bgImage.color = new Color(0.08f, 0.1f, 0.16f, 1f);
        }

        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        return canvasObj;
    }

    private static GameObject CreateButton(Transform parent, string labelText, Vector2 size, Vector2 position, Color normalColor)
    {
        GameObject buttonObj = new GameObject("Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObj.transform.SetParent(parent, false);

        RectTransform rect = buttonObj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image img = buttonObj.GetComponent<Image>();
        Sprite btnSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (btnSprite != null)
        {
            img.sprite = btnSprite;
            img.type = Image.Type.Sliced;
        }
        img.color = normalColor;

        // ボタンのインタラクションカラー
        Button btn = buttonObj.GetComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = new Color(Mathf.Min(normalColor.r * 1.15f, 1f), Mathf.Min(normalColor.g * 1.15f, 1f), Mathf.Min(normalColor.b * 1.15f, 1f), 1f);
        colors.pressedColor = new Color(normalColor.r * 0.85f, normalColor.g * 0.85f, normalColor.b * 0.85f, 1f);
        colors.selectedColor = normalColor;
        btn.colors = colors;

        // 立体感を出すために影を追加
        Shadow shadow = buttonObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        shadow.effectDistance = new Vector2(4f, -4f);

        // テキストオブジェクト
        GameObject textObj = new GameObject("Text (TMP)", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(buttonObj.transform, false);

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmpText = textObj.GetComponent<TextMeshProUGUI>();
        tmpText.text = labelText;
        tmpText.fontSize = size.y * 0.35f; // ボタンの高さに応じて自動調整
        tmpText.color = Color.white;
        tmpText.fontStyle = FontStyles.Bold;
        tmpText.alignment = TextAlignmentOptions.Center;

        // ボタンテキストにも影を追加
        Shadow textShadow = textObj.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
        textShadow.effectDistance = new Vector2(2f, -2f);

        return buttonObj;
    }

    private static void RegisterScenesToBuildSettings(string[] scenePaths)
    {
        List<EditorBuildSettingsScene> editorBuildSettingsScenes = new List<EditorBuildSettingsScene>();
        foreach (var path in scenePaths)
        {
            editorBuildSettingsScenes.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = editorBuildSettingsScenes.ToArray();
    }

    private static GameObject CreateFloatingTextPrefab(string path)
    {
        GameObject prefabObj = new GameObject("FloatingTextPrefab", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI), typeof(FloatingText));
        
        RectTransform rect = prefabObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(500, 150);

        TextMeshProUGUI tmpText = prefabObj.GetComponent<TextMeshProUGUI>();
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/RocknRollOne-Regular SDF.asset");
        if (fontAsset != null) tmpText.font = fontAsset;

        tmpText.text = "";
        tmpText.fontSize = 85;
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.fontStyle = FontStyles.Bold;
        tmpText.outlineWidth = 0.2f;
        tmpText.outlineColor = Color.black;

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(prefabObj, path);
        DestroyImmediate(prefabObj);
        return savedPrefab;
    }

    private static GameObject CreateTapEffectPrefab(string path)
    {
        // Imageは使わず、ParticleSystemをアタッチする
        GameObject prefabObj = new GameObject("TapEffectPrefab", typeof(RectTransform), typeof(ParticleSystem), typeof(TapEffect));
        
        RectTransform rect = prefabObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(150, 150);

        ParticleSystem ps = prefabObj.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            main.duration = 1.0f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(600f, 1000f);
            main.startSize = new ParticleSystem.MinMaxCurve(3f, 8f); // 粒を小さく調整
            main.gravityModifier = 180f; // UIスケールに合わせた大きな重力
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = false;

            var emission = ps.emission;
            emission.rateOverTime = 0;
            
            // 瞬時に20個の粒子を放出する設定
            ParticleSystem.Burst burst = new ParticleSystem.Burst(0f, 20);
            emission.SetBursts(new ParticleSystem.Burst[] { burst });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 15f;

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) },
                new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
            );
            colorOverLifetime.color = gradient;

            // 物理衝突の設定（2D）
            var collision = ps.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision2D;
            collision.bounce = 0.6f;
            collision.lifetimeLoss = 0.1f;
            collision.minKillSpeed = 10f;
            collision.radiusScale = 0.8f;
            collision.sendCollisionMessages = false;
        }

        var renderer = prefabObj.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 10; // UI Canvasより手前に描画
            Material defaultParticleMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
            if (defaultParticleMaterial != null)
            {
                renderer.material = defaultParticleMaterial;
            }
        }

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(prefabObj, path);
        DestroyImmediate(prefabObj);
        return savedPrefab;
    }

    private static TMP_InputField CreateInputField(Transform parent, Vector2 size, Vector2 position)
    {
        GameObject inputObj = new GameObject("NameInputField", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(TMP_InputField));
        inputObj.transform.SetParent(parent, false);
        
        RectTransform inputRect = inputObj.GetComponent<RectTransform>();
        inputRect.anchoredPosition = position;
        inputRect.sizeDelta = size;
        
        Image bgImage = inputObj.GetComponent<Image>();
        bgImage.color = new Color(0.1f, 0.1f, 0.15f, 1f);
        
        GameObject textArea = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        textArea.transform.SetParent(inputObj.transform, false);
        RectTransform areaRect = textArea.GetComponent<RectTransform>();
        areaRect.anchorMin = Vector2.zero;
        areaRect.anchorMax = Vector2.one;
        areaRect.sizeDelta = new Vector2(-20f, -10f);
        
        GameObject placeholderObj = new GameObject("Placeholder", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        placeholderObj.transform.SetParent(textArea.transform, false);
        RectTransform placeholderRect = placeholderObj.GetComponent<RectTransform>();
        placeholderRect.anchorMin = Vector2.zero;
        placeholderRect.anchorMax = Vector2.one;
        placeholderRect.sizeDelta = Vector2.zero;
        TextMeshProUGUI placeholderText = placeholderObj.GetComponent<TextMeshProUGUI>();
        
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/RocknRollOne-Regular SDF.asset");
        if (fontAsset != null) placeholderText.font = fontAsset;

        placeholderText.text = "ENTER NAME...";
        placeholderText.fontSize = size.y * 0.4f;
        placeholderText.color = new Color(1f, 1f, 1f, 0.3f);
        placeholderText.alignment = TextAlignmentOptions.Center;
        
        GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(textArea.transform, false);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        TextMeshProUGUI text = textObj.GetComponent<TextMeshProUGUI>();

        if (fontAsset != null) text.font = fontAsset;

        text.text = "";
        text.fontSize = size.y * 0.4f;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        
        TMP_InputField inputField = inputObj.GetComponent<TMP_InputField>();
        inputField.textViewport = areaRect;
        inputField.textComponent = text;
        inputField.placeholder = placeholderText;
        inputField.characterLimit = 3;
        
        return inputField;
    }
}
