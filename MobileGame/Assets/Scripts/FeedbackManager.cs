using UnityEngine;
// タップ時のポップアップテキストなどの視覚的フィードバックの生成・管理を一元化するシングルトンクラス
public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager Instance { get; private set; }

    [SerializeField] private GameObject floatingTextPrefab = default;
    [SerializeField] private GameObject tapEffectPrefab = default;
    [SerializeField] private RectTransform canvasTransform = default;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // 指定された座標にスコアやタイム加算のポップアップテキストを生成します
    public void SpawnFeedback(Vector3 position, string text, Color color)
    {
        if (floatingTextPrefab != null && canvasTransform != null)
        {
            // キャンバス上にテキスト表示用オブジェクトをインスタンス化
            GameObject floatingTextObject = Instantiate(floatingTextPrefab, canvasTransform);
            floatingTextObject.transform.position = position;
            
            FloatingText floatingText = floatingTextObject.GetComponent<FloatingText>();
            if (floatingText != null)
            {
                // 表示内容と配色を渡してアニメーションを開始させる
                floatingText.Initialize(text, color);
            }
        }

        // タップ時のひし形パーティクルエフェクト（tapEffectPrefab）を生成する
        if (tapEffectPrefab != null && canvasTransform != null)
        {
            GameObject effectObj = Instantiate(tapEffectPrefab, canvasTransform);
            effectObj.transform.position = position;
            TapEffect te = effectObj.GetComponent<TapEffect>();
            if (te != null)
            {
                te.Initialize(color);
            }
        }
    }
    // 的が消滅したときの動的バースト（破片）エフェクトを生成します。
    // UI描画の制約を完全に回避し、最前面に確実に描画します。
    public void SpawnDestroyBurst(Vector3 position, Color color)
    {
        if (canvasTransform == null) return;
        StartCoroutine(DestroyBurstRoutine(position, color));
    }

    private System.Collections.IEnumerator DestroyBurstRoutine(Vector3 position, Color color)
    {
        GameObject container = new GameObject("TargetDestroyBurst");
        container.transform.SetParent(canvasTransform, false);
        container.transform.position = position;
        container.transform.SetAsLastSibling(); // 確実に最前面に描画！

        // --- 1. 衝撃波（ショックウェーブ）の追加 ---
        GameObject ringObj = new GameObject("ShockwaveRing");
        ringObj.transform.SetParent(container.transform, false);
        RectTransform ringRect = ringObj.AddComponent<RectTransform>();
        ringRect.anchoredPosition = Vector2.zero;
        ringRect.sizeDelta = new Vector2(50f, 50f);
        ringRect.localEulerAngles = new Vector3(0f, 0f, 45f); // ひし形
        UnityEngine.UI.Image ringImg = ringObj.AddComponent<UnityEngine.UI.Image>();
        ringImg.raycastTarget = false;
        
        Color ringColor = color;
        ringColor.a = 0.6f;
        ringImg.color = ringColor;

        // --- 2. 破片（フラグメント）の増加とバリエーション ---
        int fragmentCount = Random.Range(15, 25); // 数を大幅増加
        RectTransform[] fragments = new RectTransform[fragmentCount];
        UnityEngine.UI.Image[] images = new UnityEngine.UI.Image[fragmentCount];
        Vector2[] velocities = new Vector2[fragmentCount];
        Vector3[] rotations = new Vector3[fragmentCount];
        Vector3[] baseScales = new Vector3[fragmentCount]; // 個別のスケールを保持

        for (int i = 0; i < fragmentCount; i++)
        {
            GameObject fragObj = new GameObject("Fragment");
            fragObj.transform.SetParent(container.transform, false);
            
            RectTransform rect = fragObj.AddComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            
            // 大小さまざまな破片を混ぜる
            float size = Random.Range(10f, 40f);
            rect.sizeDelta = new Vector2(size, size);
            
            UnityEngine.UI.Image img = fragObj.AddComponent<UnityEngine.UI.Image>();
            
            // 20%の確率で発光感のある「白」を混ぜて派手にする
            img.color = (Random.value < 0.2f) ? Color.white : color;
            img.raycastTarget = false;

            fragments[i] = rect;
            images[i] = img;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            // 速度もバラつかせて奥行き感を出す（より速く！）
            float speed = Random.Range(400f, 1200f);
            velocities[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            rotations[i] = new Vector3(0, 0, Random.Range(-800f, 800f)); // 回転も高速化
            baseScales[i] = Vector3.one * Random.Range(0.6f, 1.2f);
        }

        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float dt = Time.deltaTime;
            elapsed += dt;
            float progress = elapsed / duration;
            
            // 爆発特有の「最初は一気に広がり、後から空気抵抗で急減速する」イージング（3乗カーブ）
            float easeSpeed = 1f - Mathf.Pow(progress, 3f); 
            
            // ショックウェーブの拡縮とフェード
            float ringScale = Mathf.Lerp(1f, 6f, Mathf.Pow(progress, 0.5f)); // 急激に広がる
            if (ringRect != null)
            {
                ringRect.localScale = new Vector3(ringScale, ringScale, 1f);
                Color rc = ringImg.color;
                rc.a = Mathf.Lerp(0.6f, 0f, progress);
                ringImg.color = rc;
            }

            for (int i = 0; i < fragmentCount; i++)
            {
                if (fragments[i] != null)
                {
                    fragments[i].anchoredPosition += velocities[i] * easeSpeed * dt;
                    fragments[i].Rotate(rotations[i] * dt);
                    
                    // スケールを徐々に小さくする（ベーススケール基準）
                    float scaleFactor = Mathf.Lerp(1f, 0f, progress);
                    fragments[i].localScale = baseScales[i] * scaleFactor;

                    // 透明度をフェードアウト
                    Color c = images[i].color;
                    c.a = Mathf.Lerp(1f, 0f, progress);
                    images[i].color = c;
                }
            }
            yield return null;
        }

        Destroy(container);
    }
}
