using UnityEngine;

/// <summary>
/// タップ時のエフェクトを制御するクラス。
/// パーティクルシステムを再生し、すべての粒子が消滅した後に自身を破棄します。
/// </summary>
public class TapEffect : MonoBehaviour
{
    private const float MinParticleSize = 10f;
    private const float MaxParticleSize = 20f;
    private const string DefaultShaderName = "Sprites/Default";

    private ParticleSystem particleSystemComponent;

    /// <summary>
    /// エフェクトの初期化と色設定を行います
    /// </summary>
    /// <param name="color">パーティクルの色</param>
    public void Initialize(Color color)
    {
        // プレハブがCanvas直下にInstantiateされた際、Worldスケールを維持しようとして
        // localScaleが肥大化するのを防ぐため、明示的にローカルスケールをリセットします。
        transform.localScale = Vector3.one;

        particleSystemComponent = GetComponent<ParticleSystem>();
        
        // パーティクルコンポーネントが存在する場合のみ初期化を継続します
        if (particleSystemComponent != null)
        {
            var mainModule = particleSystemComponent.main;
            mainModule.startColor = color;
            
            // localScaleを1にしたので、ピクセル基準の妥当なサイズに設定します
            mainModule.startSize = new ParticleSystem.MinMaxCurve(MinParticleSize, MaxParticleSize);
            
            // 四角いブロックになるのを防ぐため、確実に丸いパーティクルになるようデフォルトマテリアルを取得
            ParticleSystemRenderer particleRenderer = GetComponent<ParticleSystemRenderer>();
            
            // マテリアルが未設定の場合はデフォルトのスプライトマテリアルを割り当てます
            if (particleRenderer != null && particleRenderer.sharedMaterial == null)
            {
                // シェーダーが見つからなくても最低限UI用のデフォルトをアサインする
                particleRenderer.material = new Material(Shader.Find(DefaultShaderName));
            }

            // 初期化が完了したためエフェクトの再生を開始します
            particleSystemComponent.Play();
        }
    }

    /// <summary>
    /// 毎フレームの更新処理。パーティクルの生存状態を監視します。
    /// </summary>
    private void Update()
    {
        // パーティクルが全て消滅したらオブジェクトを破棄します
        if (particleSystemComponent != null && !particleSystemComponent.IsAlive())
        {
            Destroy(gameObject);
        }
    }
}
