using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
// スポーンされる的（ターゲット）個別の動き、生存時間管理、アニメーション、タップ判定、およびエフェクト連携を行うクラス
public class TapTarget : MonoBehaviour, IPointerDownHandler
{
    private ScoreManager scoreManager;
    private TimeManager timeManager;
    private GameDirector gameDirector;
    private TargetType type;

    private int scorePoints = 100;
    private float lifetime = 2f;
    private float aliveTime = 0f;
    private bool isTapped = false;

    private bool isMoving = false;
    private float moveSpeed = 0f;
    private Vector3 moveDirection;

    private Vector3 baseScale = Vector3.one;

    private Image outerImage;
    private Image innerImage;
    private Image centerImage;

    // --- 案1追加：オリジナルカラー保持用 ---
    private Color originalOuterColor;
    private Color originalInnerColor;
    private Color originalCenterColor;
    // 的の種類、動きの有無、生存時間などの設定を受け取り、個別パラメータを設定して初期化します。
    public void Initialize(ScoreManager scoreMgr, TimeManager timeMgr, TargetType targetType, bool moves, float customLifetime = -1f)
    {
        scoreManager = scoreMgr;
        timeManager = timeMgr;
        type = targetType;
        isMoving = moves;

        gameDirector = FindAnyObjectByType<GameDirector>();

        CacheImages();
        ConfigureTarget(customLifetime);

        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnTap);
        }
    }
    // レンダリング用の子階層Imageコンポーネントをキャッシュします
    private void CacheImages()
    {
        outerImage = GetComponent<Image>();

        Transform innerTrans = transform.Find("InnerRing");
        if (innerTrans != null) innerImage = innerTrans.GetComponent<Image>();

        Transform centerTrans = transform.Find("CenterDot");
        if (centerTrans != null) centerImage = centerTrans.GetComponent<Image>();
    }
    // 的の種類（通常、金、ボム、時計）に応じてスコア、スケール、生存時間、配色をセットアップします
    private void ConfigureTarget(float customLifetime)
    {
        switch (type)
        {
            case TargetType.Gold:
                scorePoints = 300;
                lifetime = (customLifetime > 0) ? customLifetime * 0.5f : 1.0f;
                baseScale = new Vector3(0.7f, 0.7f, 1f);
                if (outerImage != null) outerImage.color = new Color(1f, 0.85f, 0f, 1f);
                if (innerImage != null) innerImage.color = Color.white;
                if (centerImage != null) centerImage.color = new Color(1f, 0.85f, 0f, 1f);
                break;

            case TargetType.Bomb:
                scorePoints = -200;
                lifetime = (customLifetime > 0) ? customLifetime * 1.25f : 2.5f;
                baseScale = new Vector3(1.0f, 1.0f, 1f);
                if (outerImage != null) outerImage.color = new Color(0.4f, 0.1f, 0.6f, 1f);
                if (innerImage != null) innerImage.color = new Color(0.15f, 0.15f, 0.15f, 1f);
                if (centerImage != null) centerImage.color = new Color(0.8f, 0f, 0.1f, 1f);
                break;

            case TargetType.Time:
                scorePoints = 50;
                lifetime = (customLifetime > 0) ? customLifetime * 0.75f : 1.5f;
                baseScale = new Vector3(0.85f, 0.85f, 1f);
                if (outerImage != null) outerImage.color = new Color(0f, 0.7f, 1f, 1f);
                if (innerImage != null) innerImage.color = Color.white;
                if (centerImage != null) centerImage.color = new Color(0f, 0.7f, 1f, 1f);
                break;

            case TargetType.Normal:
            default:
                scorePoints = 100;
                lifetime = (customLifetime > 0) ? customLifetime : 2.0f;
                baseScale = new Vector3(1.0f, 1.0f, 1f);
                if (outerImage != null) outerImage.color = new Color(1f, 0.2f, 0.2f, 1f);
                if (innerImage != null) innerImage.color = Color.white;
                if (centerImage != null) centerImage.color = new Color(1f, 0.2f, 0.2f, 1f);
                break;
        }

        // --- 案1追加：オリジナルカラーの保存 ---
        if (outerImage != null) originalOuterColor = outerImage.color;
        if (innerImage != null) originalInnerColor = innerImage.color;
        if (centerImage != null) originalCenterColor = centerImage.color;

        // スポーン時はスケール0にして、出現アニメーションで大きくする
        transform.localScale = Vector3.zero;

        if (isMoving)
        {
            moveSpeed = Random.Range(150f, 300f);
            moveDirection = Random.insideUnitCircle.normalized;
        }
    }

    private void Update()
    {
        // タップされて消滅演出中の場合は処理をスキップ
        if (isTapped) return;

        // カウントダウン中やポーズメニュー中は的の生存時間進行と動きを一時停止
        if (gameDirector == null || gameDirector.CurrentState != GameState.Playing) return;

        aliveTime += Time.deltaTime;

        // 生存時間を超えた場合は自然消滅（タイムアウト）
        if (aliveTime >= lifetime && !isTapped)
        {
            isTapped = true; // 重複処理を防ぐ
            if (scoreManager != null)
            {
                scoreManager.OnTargetExpired(type);
            }
            StartCoroutine(ExpireAndVanishRoutine());
            return;
        }

        UpdateSpawnAnimation();
        UpdateIdleSquashAndStretch();
        UpdateWarningBlinks();

        if (isMoving)
        {
            UpdateMovement();
        }
    }
    // 出現時のスプリング風ポップアップアニメーション演出（スライム風バウンス変形）
    private void UpdateSpawnAnimation()
    {
        if (aliveTime >= 0.45f) return;

        // 0.45秒間でビヨーンと伸縮するバウンス変形
        if (aliveTime < 0.15f)
        {
            float t = aliveTime / 0.15f;
            // 縦に潰れて横に大きく広がる
            float scaleX = Mathf.Lerp(0f, 1.3f, t);
            float scaleY = Mathf.Lerp(0f, 0.7f, t);
            transform.localScale = new Vector3(baseScale.x * scaleX, baseScale.y * scaleY, baseScale.z);
        }
        else if (aliveTime < 0.30f)
        {
            float t = (aliveTime - 0.15f) / 0.15f;
            // 縦に伸びて横に縮む
            float scaleX = Mathf.Lerp(1.3f, 0.9f, t);
            float scaleY = Mathf.Lerp(0.7f, 1.2f, t);
            transform.localScale = new Vector3(baseScale.x * scaleX, baseScale.y * scaleY, baseScale.z);
        }
        else // 0.30f から 0.45f まで
        {
            float t = (aliveTime - 0.30f) / 0.15f;
            // 本来のスケールに落ち着く
            float scaleX = Mathf.Lerp(0.9f, 1.0f, t);
            float scaleY = Mathf.Lerp(1.2f, 1.0f, t);
            transform.localScale = new Vector3(baseScale.x * scaleX, baseScale.y * scaleY, baseScale.z);
        }
    }
    // アイドリング（待機中）の呼吸のような滑らかな Squash & Stretch 伸縮
    private void UpdateIdleSquashAndStretch()
    {
        if (aliveTime < 0.45f) return; // 出現アニメーション中はスキップ

        float remainingTime = lifetime - aliveTime;
        
        // --- 案1追加：寿命が短い時のドクン、ドクンという鼓動（ハートビート） ---
        if (remainingTime < 1.0f && type != TargetType.Bomb)
        {
            // 心拍のような鋭いパルス（剰余とPowを使って鋭く立ち上がる波形を作る）
            float beatProgress = (Time.time * 2.5f) % 1f;
            float heartbeat = Mathf.Pow(1f - beatProgress, 4f); // 1から0へ急激に減衰
            
            float scaleBase = 1f + heartbeat * 0.25f; // 最大25%大きく
            transform.localScale = new Vector3(baseScale.x * scaleBase, baseScale.y * scaleBase, baseScale.z);
        }
        else
        {
            // 通常のゆったりとした呼吸（アイドリング）
            float speed = 5.0f; 
            float amplitude = 0.08f; 
            float offset = Mathf.Sin((aliveTime - 0.45f) * speed);
            float scaleX = 1f + offset * amplitude;
            float scaleY = 1f - offset * amplitude;
            transform.localScale = new Vector3(baseScale.x * scaleX, baseScale.y * scaleY, baseScale.z);
        }
    }
    // 生存時間が残り1秒を切った際、不透明度を往復させて明滅させる警告演出（ボムは除く）
    private void UpdateWarningBlinks()
    {
        float remainingTime = lifetime - aliveTime;
        if (remainingTime < 1.0f && type != TargetType.Bomb)
        {
            // --- 案1追加：赤く激しく点滅して焦燥感を煽る ---
            // 心拍と同じテンポで赤色を点滅
            float beatProgress = (Time.time * 2.5f) % 1f;
            float heartbeat = Mathf.Pow(1f - beatProgress, 3f);
            
            if (outerImage != null) outerImage.color = Color.Lerp(originalOuterColor, Color.red, heartbeat * 0.8f);
            if (innerImage != null) innerImage.color = Color.Lerp(originalInnerColor, Color.red, heartbeat * 0.8f);
            if (centerImage != null) centerImage.color = Color.Lerp(originalCenterColor, Color.red, heartbeat * 0.8f);
            
            // 全体の不透明度も少し揺らす
            SetImagesAlpha(1f - (heartbeat * 0.3f));
        }
    }
    // 的を構成するImageすべてのアルファ値を変更します
    private void SetImagesAlpha(float alpha)
    {
        if (outerImage != null)
        {
            Color c = outerImage.color;
            c.a = alpha;
            outerImage.color = c;
        }
        if (innerImage != null)
        {
            Color c = innerImage.color;
            c.a = alpha;
            innerImage.color = c;
        }
        if (centerImage != null)
        {
            Color c = centerImage.color;
            c.a = alpha;
            centerImage.color = c;
        }
    }
    // 的をランダム移動させ、生成エリア（SpawnArea）の境界線で弾性衝突（バウンド反射）させます
    private void UpdateMovement()
    {
        transform.localPosition += moveDirection * moveSpeed * Time.deltaTime;

        RectTransform parentRect = transform.parent as RectTransform;
        if (parentRect != null)
        {
            RectTransform myRect = transform as RectTransform;
            float halfWidth = myRect.rect.width * transform.localScale.x / 2f;
            float halfHeight = myRect.rect.height * transform.localScale.y / 2f;

            float minX = -parentRect.rect.width / 2f + halfWidth;
            float maxX = parentRect.rect.width / 2f - halfWidth;
            float minY = -parentRect.rect.height / 2f + halfHeight;
            float maxY = parentRect.rect.height / 2f - halfHeight;

            Vector3 localPos = transform.localPosition;

            if (localPos.x < minX)
            {
                localPos.x = minX;
                moveDirection.x = Mathf.Abs(moveDirection.x);
            }
            else if (localPos.x > maxX)
            {
                localPos.x = maxX;
                moveDirection.x = -Mathf.Abs(moveDirection.x);
            }

            if (localPos.y < minY)
            {
                localPos.y = minY;
                moveDirection.y = Mathf.Abs(moveDirection.y);
            }
            else if (localPos.y > maxY)
            {
                localPos.y = maxY;
                moveDirection.y = -Mathf.Abs(moveDirection.y);
            }

            transform.localPosition = localPos;
        }
    }
    // Unity EventSystemコールバック: プレイヤーの指（またはマウス）が触れた瞬間に呼ばれます。
    // ButtonコンポーネントのonClickは「離した瞬間」に判定されるため、移動する的では抜けが発生しやすいですが、これなら一瞬で反応します。
    public void OnPointerDown(PointerEventData eventData)
    {
        OnTap();
    }
    // プレイヤーにタップされた時の処理を実行します（多重タップ防止・消滅演出の開始）
    private void OnTap()
    {
        if (isTapped) return;
        isTapped = true;

        Button button = GetComponent<Button>();
        if (button != null)
        {
            // 多重タップとDisabled Colorによる色の上書きを防ぐため、ボタンコンポーネントを即座に破棄します
            Destroy(button);
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            // タップ直後のパーティクルが自分自身のコライダと衝突して一方向に押し出されるのを防ぐため、即座にコライダを破棄します
            Destroy(col);
        }

        // 消滅演出中に背後の的へのタップを吸い込んでしまう現象（無反応バグ）を防ぐため、RaycastTargetを無効化します
        if (outerImage != null) outerImage.raycastTarget = false;
        if (innerImage != null) innerImage.raycastTarget = false;
        if (centerImage != null) centerImage.raycastTarget = false;

        if (scoreManager != null)
        {
            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, transform.position);
            scoreManager.AddScore(scorePoints, screenPos);
        }

        // 時間的の場合は制限時間を2秒加算
        if (type == TargetType.Time && timeManager != null)
        {
            timeManager.AddTime(2.0f);
        }

        // 効果音を再生
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySe(type);
        }

        // ボムを誤爆した際は画面シェイクを実行
        if (type == TargetType.Bomb && ScreenShaker.Instance != null)
        {
            ScreenShaker.Instance.TriggerShake(0.3f, 15f);
        }

        SpawnFeedbackEffect();
        StartCoroutine(SquashAndBurstRoutine());
    }
    // タップされた瞬間に横に潰れるバーストアニメーションを実行してからオブジェクトを破棄します
    private System.Collections.IEnumerator SquashAndBurstRoutine()
    {
        float duration = 0.12f;
        float elapsed = 0f;

        Vector3 startScaleVal = transform.localScale;
        // 横にグッと潰れて縦が極端に縮むターゲットスケール
        Vector3 targetScaleVal = new Vector3(baseScale.x * 1.5f, baseScale.y * 0.4f, baseScale.z);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScaleVal, targetScaleVal, t);
            
            // アルファ値（透明度）も急激に減少させて消滅を表現
            SetImagesAlpha(Mathf.Lerp(1f, 0f, t));
            yield return null;
        }

        Destroy(gameObject);
    }
    // 的が時間切れで自然消滅する際の、灰色化（石化）とサラサラと塵になって崩れるアニメーションを実行してから破棄します
    private System.Collections.IEnumerator ExpireAndVanishRoutine()
    {
        // 1. 移動を完全に停止
        isMoving = false;

        // 2. 一瞬で灰色化（石化）
        Color grayColor = new Color(0.3f, 0.3f, 0.3f, 1f);
        if (outerImage != null) outerImage.color = grayColor;
        if (innerImage != null) innerImage.color = grayColor;
        if (centerImage != null) centerImage.color = grayColor;

        // 3. 塵（グレーの細かなパーティクル）を大量に生成して「サラサラ感」を出す
        int dustCount = 45; 
        System.Collections.Generic.List<RectTransform> dustList = new System.Collections.Generic.List<RectTransform>();
        System.Collections.Generic.List<Vector2> velocities = new System.Collections.Generic.List<Vector2>();
        System.Collections.Generic.List<float> swayOffsets = new System.Collections.Generic.List<float>();

        RectTransform myRect = transform as RectTransform;
        float radius = (myRect != null) ? myRect.rect.width / 2f : 50f;
        Vector2 centerPos = (myRect != null) ? myRect.anchoredPosition : Vector2.zero;

        // 親キャンバスに追加（UI上のローカル座標系で管理）
        for (int i = 0; i < dustCount; i++)
        {
            GameObject dustObj = new GameObject("DustParticle");
            dustObj.transform.SetParent(transform.parent, false);

            RectTransform rect = dustObj.AddComponent<RectTransform>();
            Image img = dustObj.AddComponent<Image>();
            img.raycastTarget = false;
            
            // さまざまな灰色のトーン（明るいグレー〜暗いグレー）
            float grayTone = Random.Range(0.2f, 0.5f);
            img.color = new Color(grayTone, grayTone, grayTone, 1f);

            // ターゲットの円形範囲内にランダム配置（中心寄りに多く）
            Vector2 randomOffset = Random.insideUnitCircle * (radius * Random.Range(0.2f, 0.9f));
            rect.anchoredPosition = centerPos + randomOffset;

            // 塵のサイズ（砂のように細かく）
            float size = Random.Range(4f, 10f);
            rect.sizeDelta = new Vector2(size, size);
            rect.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            dustList.Add(rect);

            // 初速は外側へ軽く弾け、その後重力で落ちる
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(20f, 120f);
            Vector2 vel = new Vector2(Mathf.Cos(angle) * 0.5f, Mathf.Sin(angle) * 0.5f) * speed;
            velocities.Add(vel);

            // 落下時に左右に揺れる（サラサラと風に舞う）ためのランダムオフセット
            swayOffsets.Add(Random.Range(0f, Mathf.PI * 2f));
        }

        // 4. アニメーション処理
        float duration = 0.8f; // 少し長めにとって崩れ落ちる余韻を残す
        float elapsed = 0f;

        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // 的本体は最初の 0.2 秒で急激に「縦に潰れながら」フェードアウト（重力で崩壊する表現）
            float bodyT = Mathf.Clamp01(elapsed / 0.2f);
            transform.localScale = new Vector3(
                startScale.x * Mathf.Lerp(1f, 0.8f, bodyT),
                startScale.y * Mathf.Lerp(1f, 0.2f, bodyT), // 縦にペシャンコになる
                startScale.z
            );
            SetImagesAlpha(Mathf.Lerp(1f, 0f, bodyT));

            // 塵（パーティクル）の物理挙動
            for (int i = 0; i < dustList.Count; i++)
            {
                if (dustList[i] == null) continue;

                Vector2 vel = velocities[i];
                // 重力による加速（下方向へ強く引かれる）
                vel.y -= 700f * Time.deltaTime; 
                // 空気抵抗で横方向の勢いを殺す
                vel.x *= (1f - 3f * Time.deltaTime); 
                velocities[i] = vel;

                // 左右への微細な揺れ（灰のように舞う）
                float sway = Mathf.Sin(Time.time * 6f + swayOffsets[i]) * 40f * Time.deltaTime;

                dustList[i].anchoredPosition += (vel + new Vector2(sway, 0)) * Time.deltaTime;

                // 塵も時間とともに徐々にフェードアウト
                float dustAlpha = 1f - (elapsed / duration); // なめらかに消える
                Image dustImg = dustList[i].GetComponent<Image>();
                if (dustImg != null)
                {
                    Color c = dustImg.color;
                    c.a = dustAlpha;
                    dustImg.color = c;
                }
                
                // 落下しながら回転
                dustList[i].Rotate(0, 0, 180f * Time.deltaTime);
            }

            yield return null;
        }

        // ゴミ掃除（残った塵オブジェクトの破棄）
        for (int i = 0; i < dustList.Count; i++)
        {
            if (dustList[i] != null)
            {
                Destroy(dustList[i].gameObject);
            }
        }

        Destroy(gameObject);
    }
    // タップされた瞬間のビジュアル演出（ポップアップ得点、および波紋エフェクト）を生成します
    private void SpawnFeedbackEffect()
    {
        if (FeedbackManager.Instance != null)
        {
            string feedbackText = "";
            Color feedbackColor = Color.white;

            switch (type)
            {
                case TargetType.Gold:
                    feedbackText = "+" + scorePoints;
                    feedbackColor = new Color(1f, 0.85f, 0f);
                    break;
                case TargetType.Bomb:
                    feedbackText = scorePoints.ToString();
                    feedbackColor = Color.red;
                    break;
                case TargetType.Time:
                    feedbackText = "+2s";
                    feedbackColor = new Color(0f, 0.7f, 1f);
                    break;
                case TargetType.Normal:
                default:
                    feedbackText = "+" + scorePoints;
                    feedbackColor = Color.green;
                    break;
            }

            FeedbackManager.Instance.SpawnFeedback(transform.position, feedbackText, feedbackColor);
            FeedbackManager.Instance.SpawnDestroyBurst(transform.position, feedbackColor);
        }
    }
}
