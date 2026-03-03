Shader "UI/GlossyCard"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _ColorTop ("Top Color", Color) = (1, 0.98, 0.9, 1)    // Light Cream
        _ColorBot ("Bottom Color", Color) = (0.9, 0.85, 0.8, 1) // Darker Cream/Beige
        _GlossStrength ("Gloss Strength", Range(0, 1)) = 0.2
        _GlossHeight ("Gloss Height", Range(0, 1)) = 0.7
        
        // Required for UI Masking
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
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

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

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
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
            };

            fixed4 _ColorTop;
            fixed4 _ColorBot;
            float _GlossStrength;
            float _GlossHeight;
            sampler2D _MainTex;
            float4 _ClipRect;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                // 1. Vertical Gradient (Mix Top and Bottom Colors)
                // We use IN.texcoord.y to blend from bottom (0) to top (1)
                fixed4 gradientColor = lerp(_ColorBot, _ColorTop, IN.texcoord.y);

                // 2. Gloss Effect (Top highlight)
                // If the pixel is near the top, make it brighter
                float gloss = smoothstep(_GlossHeight, _GlossHeight + 0.1, IN.texcoord.y);
                gradientColor.rgb += gloss * _GlossStrength;

                // 3. Apply the Shape (Alpha) from the original Sprite
                half4 texColor = tex2D(_MainTex, IN.texcoord);
                gradientColor.a *= texColor.a;

                // 4. UI Masking (Required for ScrollViews/Masks)
                gradientColor.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                
                return gradientColor;
            }
            ENDCG
        }
    }
}