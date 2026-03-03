Shader "Unlit/AntiGravityBackground"
{
    Properties
    {
        _MainTex ("Texture Pattern", 2D) = "white" {}
        
        // Exact Blue requested: #598DE9
        _Color ("Tint Color", Color) = (0.349, 0.553, 0.914, 1)
        
        [Header(Animation Settings)]
        // Drag this slider Left or Right to change Up/Down direction
        _ScrollSpeed ("Scroll Speed & Direction", Range(-2.0, 2.0)) = -0.5
    }
    SubShader
    {
        // Transparent tags in case you use a transparent PNG
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _ScrollSpeed;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 1. Calculate Scrolling
                float2 scrolledUV = i.uv;
                
                // We ADD time. If the direction is wrong, 
                // just slide _ScrollSpeed to a negative number in the Inspector.
                scrolledUV.y += _Time.y * _ScrollSpeed;

                // 2. Sample Texture
                fixed4 col = tex2D(_MainTex, scrolledUV);

                // 3. Apply the Blue Tint
                col *= _Color;

                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}