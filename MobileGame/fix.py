import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\SceneTransitionManager.cs'
with open(path, 'r', encoding='utf-8') as f:
    lines = f.readlines()

start_idx = -1
for i, line in enumerate(lines):
    if 'private IEnumerator ShatterAndLoadCoroutine(string sceneName)' in line:
        start_idx = i - 3
        break

if start_idx != -1:
    new_code = """    /// <summary>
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

        const int Columns = 6;
        const int Rows = 10;
        float cellWidth = screenWidth / Columns;
        float cellHeight = screenHeight / Rows;

        System.Collections.Generic.List<ShatterShard> shards = new System.Collections.Generic.List<ShatterShard>();

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                GameObject shardObject = new GameObject("ShatterShard", typeof(RectTransform), typeof(RawImage));
                shardObject.transform.SetParent(shatterContainer.transform, false);

                RectTransform shardRect = shardObject.GetComponent<RectTransform>();
                shardRect.anchorMin = Vector2.zero;
                shardRect.anchorMax = Vector2.zero;
                shardRect.pivot = new Vector2(0.5f, 0.5f);
                
                float centerX = (c + 0.5f) * cellWidth;
                float centerY = (r + 0.5f) * cellHeight;
                shardRect.anchoredPosition = new Vector2(centerX, centerY);
                shardRect.sizeDelta = new Vector2(cellWidth, cellHeight);

                RawImage rawImage = shardObject.GetComponent<RawImage>();
                rawImage.texture = screenshotTexture;
                rawImage.uvRect = new Rect((float)c / Columns, (float)r / Rows, 1f / Columns, 1f / Rows);

                Vector2 velocity = new Vector2(Random.Range(-300f, 300f), Random.Range(100f, 600f));
                float angularVel = Random.Range(-180f, 180f);

                shards.Add(new ShatterShard
                {
                    transform = shardRect,
                    rawImage = rawImage,
                    velocity = velocity,
                    angularVelocity = angularVel
                });
            }
        }

        // 一瞬フリーズ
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

                    Color cColor = shards[i].rawImage.color;
                    cColor.a = 1f - progress;
                    shards[i].rawImage.color = cColor;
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
"""
    with open(path, 'w', encoding='utf-8') as f:
        f.writelines(lines[:start_idx])
        f.write(new_code)
    print('Replaced successfully')
else:
    print('Function not found')
