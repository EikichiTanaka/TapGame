Shader "UI/CyberGridSpotlight"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        _GridColor ("Grid Color", Color) = (0.0, 0.8, 1.0, 1.0)
        _BgColor ("Background Color", Color) = (0.02, 0.0, 0.1, 1.0)
        _SpotlightColor ("Spotlight Color", Color) = (1.0, 0.0, 0.5, 0.4)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord  : TEXCOORD0;
            };

            fixed4 _Color;
            float4 _GridColor;
            float4 _BgColor;
            float4 _SpotlightColor;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;
                
                // --- スポットライト ---
                // 上部中央からの放射状の光
                float2 center = float2(0.5, 1.2); 
                float dist = distance(uv, center);
                // 距離に応じて減衰
                float spotIntensity = smoothstep(1.0, 0.0, dist);
                float4 finalColor = _BgColor + (_SpotlightColor * spotIntensity);

                // --- ネオングリッド（パースペクティブ付き） ---
                // 画面の下半分 (uv.y < 0.4) に床のグリッドを描画する
                if (uv.y < 0.4)
                {
                    // パース計算（奥に行くほど狭く）
                    float depth = uv.y / 0.4; // 0 (bottom) to 1 (horizon)
                    
                    // Division by zero prevention
                    float persp = 1.0 / (depth + 0.1); 
                    
                    float2 gridUV;
                    gridUV.x = (uv.x - 0.5) * persp * 6.0; // 左右の広がり
                    gridUV.y = persp * 2.5 - _Time.y * 2.0; // 奥へ進むアニメーション

                    // グリッド線を描画
                    float lineX = abs(frac(gridUV.x) - 0.5);
                    float lineY = abs(frac(gridUV.y) - 0.5);
                    
                    // パースに合わせて線を細くする
                    float lineThicknessX = 0.03 * persp;
                    float lineThicknessY = 0.05 * persp;
                    
                    float gridIntensity = 0.0;
                    // アンチエイリアスをかける（smoothstep）
                    float glowX = 1.0 - smoothstep(lineThicknessX * 0.8, lineThicknessX * 1.5, lineX);
                    float glowY = 1.0 - smoothstep(lineThicknessY * 0.8, lineThicknessY * 1.5, lineY);
                    
                    gridIntensity = max(glowX, glowY);
                    
                    // 奥に行くほどフェードアウト、手前は明るく
                    float fade = smoothstep(1.0, 0.0, depth) * 0.7;
                    
                    // 左右の端もフェードアウト
                    float edgeFade = smoothstep(0.5, 0.0, abs(uv.x - 0.5));

                    finalColor += _GridColor * gridIntensity * fade * edgeFade;
                }

                return finalColor * IN.color;
            }
            ENDCG
        }
    }
}
