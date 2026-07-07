using UnityEngine.UI;
using UnityEngine;
using TMPro;
// タイトルシーンのUI描画、スタートボタン遷移、およびTOP 5ランキングボードの読み込み描画を管理するクラス
public class TitleUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leaderboardText = default;
    public Canvas Canvas => leaderboardText != null ? leaderboardText.canvas : null;
    private void Start()
    {
        gameObject.AddComponent<TitleBackgroundManager>();
        UpdateLeaderboardUI();
    }
    // ローカルに保存されているTOP 5ランキングデータをロードしてUIに表示します
    private void UpdateLeaderboardUI()
    {
        if (leaderboardText != null)
        {
            var entries = LeaderboardManager.GetTopScores();
            string text = "TOP 5 LEADERBOARD\n\n";
            for (int i = 0; i < 5; i++)
            {
                if (i < entries.Count)
                {
                    text += string.Format("{0}. {1}\n    {2} pts  ({3})\n", i + 1, entries[i].name, entries[i].score, entries[i].date);
                }
                else
                {
                    text += string.Format("{0}. -----\n    0 pts  (--/--/--)\n", i + 1);
                }
            }
            leaderboardText.text = text;
        }
    }
    // ゲームスタートボタン押下時にフェード遷移でメインゲームシーンへ移行します
    public void OnClickStart()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadSceneWithFade("Game");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
        }
    }
}
// タイトル画面の背景を動的に生成し、アーケードライクな「浮遊するターゲット（案A）」の演出を行うクラス
// 既存のUIを隠さないよう、既存Canvasの最背面に配置します。
public class TitleBackgroundManager : MonoBehaviour
{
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
    private int targetCount = 20;
    private void Start()
    {
        // 既存のCanvasを取得（元のUIが消えないようにするため）
        TitleUIManager uiManager = GetComponent<TitleUIManager>();
        Canvas existingCanvas = uiManager != null ? uiManager.Canvas : null;
        if (existingCanvas == null)
        {
            foreach (Canvas c in FindObjectsOfType<Canvas>())
            {
                if (c.gameObject.scene.name != "DontDestroyOnLoad")
                {
                    existingCanvas = c;
                    break;
                }
            }
        }
        if (existingCanvas == null) return;
        // 既存の背景パネル（名前に "Background" または "Bg" を含むもの）の後ろに描画されるよう、インデックスを調整する
        int insertIndex = 0;
        for (int i = 0; i < existingCanvas.transform.childCount; i++)
        {
            Transform child = existingCanvas.transform.GetChild(i);
            string nameLower = child.name.ToLower();
            if (nameLower.Contains("background") || nameLower.Contains("bg"))
            {
                // 元の背景パネルは表示したままにする（青い靄を消すため）
                child.gameObject.SetActive(true);
                insertIndex = i + 1; // 元の背景パネルのすぐ上（手前）に描画する
                break;
            }
        }
        // 背景用のコンテナを作成し、適切なインデックスに配置（元の背景とテキストの中間）
        GameObject bgContainer = new GameObject("BackgroundContainer");
        bgContainer.transform.SetParent(existingCanvas.transform, false);
        bgContainer.transform.SetSiblingIndex(insertIndex);
        // 浮遊するターゲット（様々な色の四角形）の生成
        targets = new FloatingTarget[targetCount];
        Color[] colors = new Color[] {
            new Color(0f, 0.8f, 1f, 0.05f),   // Cyan
            new Color(1f, 0.8f, 0f, 0.05f),   // Yellow
            new Color(0.2f, 1f, 0.5f, 0.05f), // Lime
            new Color(1f, 0.3f, 0.5f, 0.05f), // Pink
            new Color(1f, 0.5f, 0f, 0.05f),   // Orange
            new Color(0.6f, 0.2f, 1f, 0.05f)  // Purple
        };
        for (int i = 0; i < targetCount; i++)
        {
            GameObject targetObj = new GameObject("FloatingTarget_" + i);
            targetObj.transform.SetParent(bgContainer.transform, false);
            RectTransform rect = targetObj.AddComponent<RectTransform>();
            // 大小さまざまなサイズ
            float size = Random.Range(60f, 350f);
            rect.sizeDelta = new Vector2(size, size);
            // 初期位置をランダムに
            rect.anchoredPosition = new Vector2(
                Random.Range(-600f, 600f),
                Random.Range(-1200f, 1200f)
            );
            // 初期角度をランダムに
            rect.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, 360f));
            UnityEngine.UI.Image img = targetObj.AddComponent<UnityEngine.UI.Image>();
            img.raycastTarget = false;
            img.color = colors[Random.Range(0, colors.Length)];
            targets[i] = new FloatingTarget
            {
                rect = rect,
                image = img,
                floatSpeed = Random.Range(30f, 120f),
                wobbleSpeed = Random.Range(0.3f, 1.5f),
                wobbleAmount = Random.Range(30f, 150f),
                rotationSpeed = Random.Range(-45f, 45f),
                timeOffset = Random.Range(0f, 100f)
            };
        }
    }
    private void Update()
    {
        if (targets == null || targets.Length == 0) return;
        // 画面遷移などでCanvas（とTargetのRectTransform）が破棄された直後のアクセスを防ぐ
        if (targets[0] == null || targets[0].rect == null) return;
        float dt = Time.deltaTime;
        float time = Time.time;
        for (int i = 0; i < targets.Length; i++)
        {
            var t = targets[i];
            // 上方向への移動
            Vector2 pos = t.rect.anchoredPosition;
            pos.y += t.floatSpeed * dt;
            // X軸方向のゆらぎ（サイン波）
            float wobble = Mathf.Sin((time + t.timeOffset) * t.wobbleSpeed) * t.wobbleAmount * dt;
            pos.x += wobble;
            // 画面上部へ抜けたら下から再出現
            if (pos.y > 1500f)
            {
                pos.y = -1500f;
                pos.x = Random.Range(-600f, 600f);
            }
            t.rect.anchoredPosition = pos;
            // ゆっくり回転させる（スクエア画像がダイヤ型に見えたりする）
            t.rect.Rotate(0f, 0f, t.rotationSpeed * dt);
            // アルファ値（透明度）をゆっくり明滅させてホログラム感を出す
            float alpha = 0.02f + Mathf.Abs(Mathf.Sin((time + t.timeOffset) * 0.5f)) * 0.06f;
            Color c = t.image.color;
            c.a = alpha;
            t.image.color = c;
        }
    }
}
// スマホ画面向けにUIテキストやボタンのサイズをプログラム実行時に自動的に微調整（1.60倍 / 1.35倍）するクラス
