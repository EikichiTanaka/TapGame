import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\SceneTransitionManager.cs'
with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace ShatterShard
old_shard = """    // 画面割れ（グラスクラッシュ）演出用の破片情報を保持するクラス
    private class ShatterShard
    {
        public RectTransform transform;
        public RawImage rawImage;
        public Vector2 velocity;
        public float angularVelocity;
    }"""
new_shard = """    // 画面割れ（グラスクラッシュ）演出用の破片情報を保持するクラス
    private class ShatterShard
    {
        public RectTransform transform;
        public TriangleGraphic triangleGraphic;
        public Vector2 velocity;
        public float angularVelocity;
    }"""
content = content.replace(old_shard, new_shard)

start_idx = content.find("    /// <summary>\n    /// 画面キャプチャを取得し")

new_coroutine = """    /// <summary>
    /// 画面キャプチャを取得し、グリッド状に分割した破片を落下させてシーンを切り替えるコルーチン
    /// </summary>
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

        const int GridColumns = 6;
        const int GridRows = 10;
        const float GridJitterRatio = 0.4f;
        float cellWidth = screenWidth / GridColumns;
        float cellHeight = screenHeight / GridRows;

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

                    GameObject shardObject = new GameObject("ShatterShard", typeof(RectTransform), typeof(TriangleGraphic));
                    shardObject.transform.SetParent(shatterContainer.transform, false);

                    RectTransform shardRect = shardObject.GetComponent<RectTransform>();
                    shardRect.anchorMin = Vector2.zero;
                    shardRect.anchorMax = Vector2.zero;
                    shardRect.pivot = new Vector2(0.5f, 0.5f);
                    shardRect.anchoredPosition = centroid;
                    shardRect.sizeDelta = new Vector2(screenWidth, screenHeight);

                    TriangleGraphic graphic = shardObject.GetComponent<TriangleGraphic>();
                    graphic.texture = screenshotTexture;
                    graphic.raycastTarget = false;
                    for (int j = 0; j < 3; j++)
                    {
                        graphic.vertices[j] = triVerts[i][j] - centroid;
                        graphic.uvs[j] = triUvs[i][j];
                    }
                    graphic.SetAllDirty();

                    Vector2 velocity = new Vector2(Random.Range(-300f, 300f), Random.Range(100f, 600f));
                    float angularVel = Random.Range(-180f, 180f);

                    shards.Add(new ShatterShard
                    {
                        transform = shardRect,
                        triangleGraphic = graphic,
                        velocity = velocity,
                        angularVelocity = angularVel
                    });
                }
            }
        }

        float freezeTimer = 0.2f;
        while (freezeTimer > 0f)
        {
            freezeTimer -= Time.deltaTime;
            yield return null;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(TargetType.Bomb); 
        }

        SceneManager.LoadScene(sceneName);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(sceneName);
        }

        yield return null;

        const float Gravity = 1500f;
        const float FallDuration = 1.0f;
        float elapsedTime = 0f;

        while (elapsedTime < FallDuration)
        {
            float dt = Time.deltaTime;
            float progress = elapsedTime / FallDuration;
            
            for (int i = 0; i < shards.Count; i++)
            {
                if (shards[i].transform != null)
                {
                    shards[i].transform.anchoredPosition += shards[i].velocity * dt;
                    shards[i].velocity.y -= Gravity * dt;
                    shards[i].transform.Rotate(0f, 0f, shards[i].angularVelocity * dt);

                    Color cColor = shards[i].triangleGraphic.color;
                    cColor.a = 1f - progress;
                    shards[i].triangleGraphic.color = cColor;
                }
            }

            elapsedTime += dt;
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

public class TriangleGraphic : UnityEngine.UI.Graphic
{
    public Texture texture;
    public Vector2[] vertices = new Vector2[3];
    public Vector2[] uvs = new Vector2[3];

    public override Texture mainTexture => texture != null ? texture : Texture2D.whiteTexture;

    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
    {
        vh.Clear();
        UIVertex vert = UIVertex.simpleVert;
        vert.color = this.color;

        for (int i = 0; i < 3; i++)
        {
            vert.position = vertices[i];
            vert.uv0 = uvs[i];
            vh.AddVert(vert);
        }

        vh.AddTriangle(0, 2, 1);
        vh.AddTriangle(0, 1, 2);
    }
}
"""

content = content[:start_idx] + new_coroutine

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print('Triangle replacement successful')
