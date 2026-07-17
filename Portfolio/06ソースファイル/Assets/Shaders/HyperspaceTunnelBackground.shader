Shader "UI/HyperspaceTunnel"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        _Color1 ("Ring Color (Pink)", Color) = (1.0, 0.0, 0.5, 1.0)
        _Color2 ("Line Color (Cyan)", Color) = (0.0, 0.8, 1.0, 1.0)
        _BgColor ("Background", Color) = (0.05, 0.0, 0.1, 1.0)
        _Speed ("Speed", Float) = 2.0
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
            float4 _Color1;
            float4 _Color2;
            float4 _BgColor;
            float _Speed;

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
                // UVを -0.5 ～ 0.5 に変換して画面中央を原点にする
                float2 uv = IN.texcoord - 0.5;
                
                // 極座標への変換
                float r = length(uv);
                float a = atan2(uv.y, uv.x); // -PI から PI

                // ゼロ除算防止
                r = max(r, 0.001);

                // トンネルのUV空間
                // Z方向（奥から手前へ）の計算
                float tunnelZ = 0.2 / r; 
                float2 tUV = float2(a / 3.14159265, tunnelZ - _Time.y * _Speed);

                // --- ネオンリング（奥行き方向の輪） ---
                float rings = sin(tUV.y * 30.0);
                // リングを細く鋭く発光させる
                float ringGlow = smoothstep(0.85, 1.0, rings);

                // --- スピードライン（トンネルの壁に沿った光の筋） ---
                // 波打つように曲げる
                float lines = sin(tUV.x * 20.0 + sin(tUV.y * 2.0) * 0.5);
                float lineGlow = smoothstep(0.9, 1.0, lines);

                // --- 色の合成 ---
                // ベース色にリングとラインを加算
                float4 finalColor = _BgColor;
                finalColor += _Color1 * ringGlow;
                finalColor += _Color2 * lineGlow;

                // --- フェードアウト処理 ---
                // 奥（画面中央付近）は暗く吸い込まれるようにする
                float centerDark = smoothstep(0.0, 0.3, r);
                // 四隅（画面端）は少し暗くする（ビネット効果）
                float vignette = smoothstep(0.7, 0.2, r);

                finalColor *= centerDark * vignette;

                return finalColor * IN.color;
            }
            ENDCG
        }
    }
}
