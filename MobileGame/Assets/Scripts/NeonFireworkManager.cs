using UnityEngine;
using UnityEngine.UI;
using System.Collections;
// プレイヤーのスコアに応じて派手さが変わる、デジタルネオン花火をリザルト画面の背景に打ち上げるエフェクトマネージャー
public class NeonFireworkManager : MonoBehaviour
{
    private RectTransform parentRect;
    private int score;
    
    private readonly Color[] fireworkColors = new Color[] {
        new Color(1f, 0f, 0.5f, 1f), // Pink
        new Color(0f, 0.8f, 1f, 1f), // Cyan
        new Color(1f, 0.85f, 0f, 1f), // Yellow
        new Color(0.2f, 1f, 0.2f, 1f) // Green
    };

    private void Start()
    {
        parentRect = GetComponent<RectTransform>();
        if (parentRect == null) return;

        // プレイヤーの最終スコアを取得
        score = PlayerPrefs.GetInt("LastScore", 0);

        // 背景を花火が映える真夜中の色に設定し、過去のシェーダーがあれば解除
        Image bg = GetComponent<Image>();
        if (bg != null) {
            bg.material = null; 
            bg.color = new Color(0.02f, 0.0f, 0.08f, 1.0f); // 深い夜空の色
        }

        StartCoroutine(FireworkRoutine());
    }

    private IEnumerator FireworkRoutine()
    {
        while (true)
        {
            // スコアによる花火の派手さの調整：少し控えめに落ち着かせる
            float spawnDelay = 1.5f;
            int sparkCount = 15;
            float sparkSpeed = 300f;

            if (score > 5000) 
            { 
                spawnDelay = 0.4f; 
                sparkCount = 60;  
                sparkSpeed = 650f;
            }
            else if (score > 2000) 
            { 
                spawnDelay = 0.8f; 
                sparkCount = 40; 
                sparkSpeed = 500f; 
            }
            else if (score > 1000) 
            { 
                spawnDelay = 1.2f; 
                sparkCount = 25; 
                sparkSpeed = 400f; 
            }

            SpawnFirework(sparkCount, sparkSpeed);
            
            // ランダムな間隔で次を打ち上げる
            yield return new WaitForSeconds(Random.Range(spawnDelay * 0.5f, spawnDelay * 1.5f));
        }
    }

    private void SpawnFirework(int sparkCount, float baseSpeed)
    {
        // 画面内のランダムな位置に打ち上げ（上半分〜中央付近）
        Vector2 spawnPos = new Vector2(
            Random.Range(-parentRect.rect.width / 2f + 100f, parentRect.rect.width / 2f - 100f),
            Random.Range(-parentRect.rect.height / 4f, parentRect.rect.height / 2f - 100f)
        );

        // 爆発のベース色（複数の色を混ぜて華やかに）
        Color mainColor = fireworkColors[Random.Range(0, fireworkColors.Length)];
        Color subColor = fireworkColors[Random.Range(0, fireworkColors.Length)];

        for (int i = 0; i < sparkCount; i++)
        {
            GameObject sparkObj = new GameObject("Spark");
            sparkObj.transform.SetParent(transform, false);
            
            RectTransform rect = sparkObj.AddComponent<RectTransform>();
            Image img = sparkObj.AddComponent<Image>();
            img.raycastTarget = false;
            
            // 四角形をランダムに回転させてキラキラ感を出す
            rect.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            
            // メイン色とサブ色をランダムにブレンド
            img.color = Color.Lerp(mainColor, subColor, Random.value);
            
            // サイズを少し控えめな大きさに
            float size = Random.Range(10f, 22f);
            rect.sizeDelta = new Vector2(size, size);
            rect.anchoredPosition = spawnPos;
            
            // 放射状のランダムな速度ベクトル
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(baseSpeed * 0.4f, baseSpeed * 1.3f);
            Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

            StartCoroutine(AnimateSpark(rect, img, velocity));
        }
    }

    private IEnumerator AnimateSpark(RectTransform rect, Image img, Vector2 velocity)
    {
        float lifetime = Random.Range(1.0f, 1.8f);
        float elapsed = 0f;
        Color startColor = img.color;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            
            // 下方向への重力
            velocity.y -= 400f * Time.deltaTime;
            // 空気抵抗で徐々に減速
            velocity *= (1f - 2.5f * Time.deltaTime);

            rect.anchoredPosition += velocity * Time.deltaTime;
            
            // 時間経過でフェードアウト＆縮小
            float normalizedTime = elapsed / lifetime;
            float alpha = 1f - normalizedTime;
            
            // 色を白っぽく光らせてから本来の色へ戻す（より花火っぽく）
            Color currentColor = Color.Lerp(Color.white, startColor, normalizedTime * 2f);
            currentColor.a = alpha * startColor.a;
            img.color = currentColor;
            
            rect.localScale = Vector3.one * alpha;

            yield return null;
        }
        
        Destroy(rect.gameObject);
    }
}
