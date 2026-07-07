using UnityEngine;
// タップ時のエフェクトを制御するクラス。
// パーティクルシステムを再生し、すべての粒子が消滅した後に自身を破棄します。
public class TapEffect : MonoBehaviour
{
    private ParticleSystem particleSystemComponent;
    // エフェクトの初期化と色設定を行います
    public void Initialize(Color color)
    {
        // プレハブがCanvas直下にInstantiateされた際、Worldスケールを維持しようとして
        // localScaleが肥大化するのを防ぐため、明示的にローカルスケールをリセットします。
        transform.localScale = Vector3.one;

        particleSystemComponent = GetComponent<ParticleSystem>();
        if (particleSystemComponent != null)
        {
            var mainModule = particleSystemComponent.main;
            mainModule.startColor = color;
            
            // localScaleを1にしたので、ピクセル基準の妥当なサイズ（10〜20ピクセル相当）に設定します
            mainModule.startSize = new ParticleSystem.MinMaxCurve(10f, 20f);
            
            // 四角いブロックになるのを防ぐため、確実に丸いパーティクルになるようデフォルトマテリアルを取得
            ParticleSystemRenderer renderer = GetComponent<ParticleSystemRenderer>();
            if (renderer != null && renderer.sharedMaterial == null)
            {
                // シェーダーが見つからなくても最低限UI用のデフォルトをアサインする
                renderer.material = new Material(Shader.Find("Sprites/Default"));
            }

            particleSystemComponent.Play();
        }
    }

    private void Update()
    {
        // パーティクルが全て消滅したらオブジェクトを破棄します
        if (particleSystemComponent != null && !particleSystemComponent.IsAlive())
        {
            Destroy(gameObject);
        }
    }
}
