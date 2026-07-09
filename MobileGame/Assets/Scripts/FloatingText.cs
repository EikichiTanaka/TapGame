using UnityEngine;
using TMPro;

/// <summary>
/// タップ時に加算されたスコアや制限時間のテキストを、上方向に浮遊しながらフェードアウトさせるクラス
/// </summary>
public class FloatingText : MonoBehaviour
{
    private TextMeshProUGUI textComponent;
    private float timer = 0f;
    
    private Vector3 initialPosition;
    private Vector3 targetPosition;

    private const float TextLifetime = 1.2f;            
    private const float TargetFontSize = 60f;          
    private const float RandomSpreadRangeX = 50f;      
    private const float FloatingDistanceY = 150f;      
    private const float PopDurationThreshold = 0.15f;  
    private const float PeakScale = 1.5f;              
    private const float EndScale = 0.8f;               
    private const float EasePower = 3f;
    private const float HalfPi = Mathf.PI / 2f;
    private const float AlphaMultiplier = 2f;

    /// <summary>
    /// 表示するテキスト内容と文字色を設定し、アニメーションパラメータを初期化します
    /// </summary>
    public void Initialize(string text, Color color)
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        if (textComponent != null)
        {
            textComponent.text = text;
            textComponent.color = color;
            textComponent.fontSize = TargetFontSize;
            // クリック判定を吸い込まないように無効化
            textComponent.raycastTarget = false; 
        }
        
        // 浮遊アニメーションの開始点と目標地点を決定
        initialPosition = transform.localPosition;
        float randomX = Random.Range(-RandomSpreadRangeX, RandomSpreadRangeX);
        targetPosition = initialPosition + new Vector3(randomX, FloatingDistanceY, 0f);
        
        // 出現した瞬間に文字が巨大化して見える現象を防ぐため、スケールを一度0にします
        transform.localScale = Vector3.zero;
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        timer += Time.deltaTime;
        float progress = timer / TextLifetime;

        // プレイヤーが獲得したスコアを一目で視認しやすくするため、イーズアウト（減速）をかけながら上昇させます
        float easeOut = 1f - Mathf.Pow(1f - progress, EasePower);
        transform.localPosition = Vector3.Lerp(initialPosition, targetPosition, easeOut);

        // スコア加算の瞬間的な心地よさと視認性を高めるため、出現時に弾むようなポップアップ演出を行います
        if (progress < PopDurationThreshold)
        {
            float scaleProgress = progress / PopDurationThreshold;
            float scale = Mathf.Lerp(0f, PeakScale, Mathf.Sin(scaleProgress * HalfPi));
            transform.localScale = new Vector3(scale, scale, 1f);
        }
        else
        {
            float scaleProgress = (progress - PopDurationThreshold) / (1f - PopDurationThreshold);
            float scale = Mathf.Lerp(PeakScale, EndScale, scaleProgress);
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        // 画面上にスコア表示が残り続けてプレイの邪魔にならないよう、演出の後半から滑らかにフェードアウトさせます
        if (textComponent != null)
        {
            float alpha = Mathf.Clamp01((1f - progress) * AlphaMultiplier);
            Color adjustedColor = textComponent.color;
            adjustedColor.a = alpha;
            textComponent.color = adjustedColor;
        }

        // テキストの生存時間を過ぎたら破棄
        if (timer >= TextLifetime)
        {
            Destroy(gameObject);
        }
    }
}
