Shader "UI/AuroraFluid"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        _Color1 ("Color 1 (Neon Pink)", Color) = (1.0, 0.0, 0.5, 1.0)
        _Color2 ("Color 2 (Aqua Blue)", Color) = (0.0, 0.8, 1.0, 1.0)
        _Color3 ("Color 3 (Dark Purple)", Color) = (0.1, 0.0, 0.2, 1.0)
        _Speed ("Animation Speed", Float) = 0.5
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
            float4 _Color3;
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
                float2 uv = IN.texcoord;
                float t = _Time.y * _Speed;

                // スムーズな流体のような波を作る
                float wave1 = sin(uv.x * 2.5 + t * 0.8) * 0.5 + 0.5;
                float wave2 = sin(uv.x * 4.0 - t * 0.5 + uv.y * 3.0) * 0.5 + 0.5;
                float wave3 = sin(uv.y * 2.0 + t * 1.1) * 0.5 + 0.5;
                
                // 波を複雑に合成
                float mix1 = (wave1 + wave2) * 0.5;
                
                // 下から上へのベースグラデーション（Dark Purple -> Neon Pink）
                float4 baseColor = lerp(_Color3, _Color1, uv.y); 
                
                // そこに波の動きに合わせてAqua Blueを混ぜ込む
                float4 finalColor = lerp(baseColor, _Color2, mix1 * wave3 * 0.7);
                
                // 全体的に落ち着いた雰囲気を出すために少し暗くする
                finalColor.rgb *= 0.85;

                return finalColor * IN.color;
            }
            ENDCG
        }
    }
}
