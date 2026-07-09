using UnityEngine;
using System.Collections;
using UnityEngine.UI;

/// <summary>
/// タップ時のポップアップテキストなどの視覚的フィードバックの生成・管理を一元化するシングルトンクラス
/// </summary>
public class FeedbackManager : MonoBehaviour
{
    /// <summary>
    /// シングルトンインスタンス
    /// </summary>
    public static FeedbackManager Instance { get; private set; }

    [SerializeField] private GameObject floatingTextPrefab = default;
    [SerializeField] private GameObject tapEffectPrefab = default;
    [SerializeField] private RectTransform canvasTransform = default;

    private const float ShockwaveSize = 50f;
    private const float ShockwaveRotationZ = 45f;
    private const float ShockwaveAlpha = 0.6f;
    private const int MinFragmentCount = 15;
    private const int MaxFragmentCount = 25;
    private const float MinFragmentSize = 10f;
    private const float MaxFragmentSize = 40f;
    private const float WhiteFragmentProbability = 0.2f;
    private const float MinFragmentSpeed = 400f;
    private const float MaxFragmentSpeed = 1200f;
    private const float MinFragmentRotation = -800f;
    private const float MaxFragmentRotation = 800f;
    private const float MinFragmentScale = 0.6f;
    private const float MaxFragmentScale = 1.2f;
    private const float BurstDuration = 0.5f;
    private const float EasePower = 3f;
    private const float ShockwaveMinScale = 1f;
    private const float ShockwaveMaxScale = 6f;
    private const float ShockwaveScaleEasePower = 0.5f;

    /// <summary>
    /// 初期化処理
    /// </summary>
    private void Awake()
    {
        // 既存のインスタンスが存在しない場合のみ自身を登録
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 指定された座標にスコアやタイム加算のポップアップテキストを生成します
    /// </summary>
    public void SpawnFeedback(Vector3 position, string text, Color color)
    {
        // テキスト表示用オブジェクトの生成
        if (floatingTextPrefab != null && canvasTransform != null)
        {
            GameObject floatingTextObject = Instantiate(floatingTextPrefab, canvasTransform);
            floatingTextObject.transform.position = position;
            
            FloatingText floatingText = floatingTextObject.GetComponent<FloatingText>();
            if (floatingText != null)
            {
                floatingText.Initialize(text, color);
            }
        }

        // タップエフェクトの生成
        if (tapEffectPrefab != null && canvasTransform != null)
        {
            GameObject effectObject = Instantiate(tapEffectPrefab, canvasTransform);
            effectObject.transform.position = position;
            TapEffect tapEffect = effectObject.GetComponent<TapEffect>();
            if (tapEffect != null)
            {
                tapEffect.Initialize(color);
            }
        }
    }

    /// <summary>
    /// 的が消滅したときの動的バースト（破片）エフェクトを生成します。
    /// UI描画の制約を完全に回避し、最前面に確実に描画します。
    /// </summary>
    public void SpawnDestroyBurst(Vector3 position, Color color)
    {
        if (canvasTransform == null)
        {
            return;
        }
        StartCoroutine(DestroyBurstRoutine(position, color));
    }

    /// <summary>
    /// 破壊バーストエフェクトのルーチン
    /// </summary>
    private IEnumerator DestroyBurstRoutine(Vector3 position, Color color)
    {
        // 最前面への描画設定
        GameObject containerObject = new GameObject("TargetDestroyBurst");
        containerObject.transform.SetParent(canvasTransform, false);
        containerObject.transform.position = position;
        containerObject.transform.SetAsLastSibling();

        // 衝撃波リングの追加
        GameObject ringObject = new GameObject("ShockwaveRing");
        ringObject.transform.SetParent(containerObject.transform, false);
        RectTransform ringRectTransform = ringObject.AddComponent<RectTransform>();
        ringRectTransform.anchoredPosition = Vector2.zero;
        ringRectTransform.sizeDelta = new Vector2(ShockwaveSize, ShockwaveSize);
        ringRectTransform.localEulerAngles = new Vector3(0f, 0f, ShockwaveRotationZ);
        Image ringImage = ringObject.AddComponent<Image>();
        ringImage.raycastTarget = false;
        
        Color currentRingColor = color;
        currentRingColor.a = ShockwaveAlpha;
        ringImage.color = currentRingColor;

        // 破片の生成と設定
        int fragmentCount = Random.Range(MinFragmentCount, MaxFragmentCount);
        RectTransform[] fragmentTransforms = new RectTransform[fragmentCount];
        Image[] fragmentImages = new Image[fragmentCount];
        Vector2[] fragmentVelocities = new Vector2[fragmentCount];
        Vector3[] fragmentRotations = new Vector3[fragmentCount];
        Vector3[] fragmentBaseScales = new Vector3[fragmentCount];

        for (int i = 0; i < fragmentCount; i++)
        {
            GameObject fragmentObject = new GameObject("Fragment");
            fragmentObject.transform.SetParent(containerObject.transform, false);
            
            RectTransform fragmentRect = fragmentObject.AddComponent<RectTransform>();
            fragmentRect.anchoredPosition = Vector2.zero;
            
            float size = Random.Range(MinFragmentSize, MaxFragmentSize);
            fragmentRect.sizeDelta = new Vector2(size, size);
            
            Image fragmentImage = fragmentObject.AddComponent<Image>();
            fragmentImage.color = (Random.value < WhiteFragmentProbability) ? Color.white : color;
            fragmentImage.raycastTarget = false;

            fragmentTransforms[i] = fragmentRect;
            fragmentImages[i] = fragmentImage;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(MinFragmentSpeed, MaxFragmentSpeed);
            fragmentVelocities[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            fragmentRotations[i] = new Vector3(0f, 0f, Random.Range(MinFragmentRotation, MaxFragmentRotation));
            fragmentBaseScales[i] = Vector3.one * Random.Range(MinFragmentScale, MaxFragmentScale);
        }

        float elapsed = 0f;

        // アニメーションループ
        while (elapsed < BurstDuration)
        {
            float deltaTime = Time.deltaTime;
            elapsed += deltaTime;
            float progress = elapsed / BurstDuration;
            
            // イージングを用いた減速
            float easeSpeed = 1f - Mathf.Pow(progress, EasePower); 
            
            // リングの拡縮とフェードアウト
            float ringScale = Mathf.Lerp(ShockwaveMinScale, ShockwaveMaxScale, Mathf.Pow(progress, ShockwaveScaleEasePower));
            if (ringRectTransform != null)
            {
                ringRectTransform.localScale = new Vector3(ringScale, ringScale, 1f);
                Color ringFadeColor = ringImage.color;
                ringFadeColor.a = Mathf.Lerp(ShockwaveAlpha, 0f, progress);
                ringImage.color = ringFadeColor;
            }

            // 各破片の移動・回転・フェード
            for (int i = 0; i < fragmentCount; i++)
            {
                if (fragmentTransforms[i] != null)
                {
                    fragmentTransforms[i].anchoredPosition += fragmentVelocities[i] * easeSpeed * deltaTime;
                    fragmentTransforms[i].Rotate(fragmentRotations[i] * deltaTime);
                    
                    float scaleFactor = Mathf.Lerp(1f, 0f, progress);
                    fragmentTransforms[i].localScale = fragmentBaseScales[i] * scaleFactor;

                    Color fragmentFadeColor = fragmentImages[i].color;
                    fragmentFadeColor.a = Mathf.Lerp(1f, 0f, progress);
                    fragmentImages[i].color = fragmentFadeColor;
                }
            }
            yield return null;
        }

        Destroy(containerObject);
    }
}
