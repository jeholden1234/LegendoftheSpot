
Shader "Custom/PauseBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurSize ("Blur Size", Range(0, 5)) = 2
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Pass
        {
            ZTest Always
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BlurSize;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 offset = _MainTex_TexelSize.xy * _BlurSize;

                fixed4 color = 0;
                color += tex2D(_MainTex, i.uv + offset * float2(-1, -1));
                color += tex2D(_MainTex, i.uv + offset * float2( 1, -1));
                color += tex2D(_MainTex, i.uv + offset * float2(-1,  1));
                color += tex2D(_MainTex, i.uv + offset * float2( 1,  1));
                color += tex2D(_MainTex, i.uv);
                return color / 5;
            }
            ENDHLSL
        }
    }
}
