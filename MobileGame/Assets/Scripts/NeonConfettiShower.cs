using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
// リザルト画面でネオンカラーの紙吹雪（四角、ひし形、長方形）を上から降らせるUIエフェクトクラス
public class NeonConfettiShower : MonoBehaviour
{
    private class Confetti
    {
        public RectTransform rect;
        public Image image;
        public float speed;
        public float rotationSpeed;
        public float wobbleSpeed;
        public float wobbleAmount;
        public float timeOffset;
    }

    private List<Confetti> confettiList = new List<Confetti>();
    private RectTransform parentRect;

    private readonly Color[] neonColors = new Color[]
    {
        new Color(1.0f, 0.0f, 0.5f, 0.8f), // Neon Pink
        new Color(0.0f, 0.8f, 1.0f, 0.8f), // Aqua Blue
        new Color(1.0f, 0.85f, 0.0f, 0.8f), // Neon Yellow
        new Color(0.2f, 1.0f, 0.2f, 0.8f)  // Neon Green
    };

    private void Start()
    {
        parentRect = GetComponent<RectTransform>();
        if (parentRect == null) return;

        // 背景色を深い紫のグラデーション風（単色）に設定
        Image bgImage = GetComponent<Image>();
        if (bgImage != null)
        {
            bgImage.color = new Color(0.05f, 0.0f, 0.15f, 1.0f); // 深い紫
            bgImage.material = null; // 以前のオーロラマテリアルがあれば解除
        }

        // 紙吹雪を生成
        for (int i = 0; i < 40; i++)
        {
            SpawnConfetti();
        }
    }

    private void SpawnConfetti()
    {
        GameObject obj = new GameObject("Confetti");
        obj.transform.SetParent(transform, false);
        
        RectTransform rect = obj.AddComponent<RectTransform>();
        Image img = obj.AddComponent<Image>();
        img.raycastTarget = false;

        // ランダムな形（正方形、長方形）
        float width = Random.Range(15f, 35f);
        float height = Random.Range(15f, 35f);
        // 時々長方形にする
        if (Random.value < 0.3f) height *= 2f;
        
        rect.sizeDelta = new Vector2(width, height);

        // ランダムな色
        img.color = neonColors[Random.Range(0, neonColors.Length)];

        Confetti c = new Confetti
        {
            rect = rect,
            image = img,
            speed = Random.Range(100f, 300f),
            rotationSpeed = Random.Range(-200f, 200f),
            wobbleSpeed = Random.Range(1f, 3f),
            wobbleAmount = Random.Range(30f, 80f),
            timeOffset = Random.Range(0f, 100f)
        };

        ResetConfettiPosition(c, true);
        confettiList.Add(c);
    }

    private void ResetConfettiPosition(Confetti c, bool randomY)
    {
        float startX = Random.Range(-parentRect.rect.width / 2f, parentRect.rect.width / 2f);
        float startY = parentRect.rect.height / 2f + 50f;
        
        // 初回のみ画面内に散りばめる
        if (randomY)
        {
            startY = Random.Range(-parentRect.rect.height / 2f, parentRect.rect.height / 2f);
        }

        c.rect.anchoredPosition = new Vector2(startX, startY);
        c.rect.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
    }

    private void Update()
    {
        if (parentRect == null) return;

        float bottomY = -parentRect.rect.height / 2f - 50f;
        float time = Time.time;

        foreach (var c in confettiList)
        {
            // 落下と揺れ
            Vector2 pos = c.rect.anchoredPosition;
            pos.y -= c.speed * Time.deltaTime;
            pos.x += Mathf.Sin((time + c.timeOffset) * c.wobbleSpeed) * c.wobbleAmount * Time.deltaTime;
            c.rect.anchoredPosition = pos;

            // 回転
            c.rect.Rotate(0, 0, c.rotationSpeed * Time.deltaTime);

            // 画面下部に消えたら上から再出現
            if (pos.y < bottomY)
            {
                ResetConfettiPosition(c, false);
            }
        }
    }
}
