Shader "UI/GaussianBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurSize ("Blur Size", Range(0, 0.1)) = 0.005
    }
    
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        
        // Pass 0: Horizontal blur
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            sampler2D _MainTex;
            float _BlurSize;
            static const float weights[5] = {0.0545, 0.2442, 0.4026, 0.2442, 0.0545};
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = 0;
                for (int j = -2; j <= 2; j++)
                {
                    col += tex2D(_MainTex, i.uv + float2(_BlurSize * j, 0)) * weights[j + 2];
                }
                return col;
            }
            ENDCG
        }
        
        // Pass 1: Vertical blur
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            sampler2D _MainTex;
            float _BlurSize;
            static const float weights[5] = {0.0545, 0.2442, 0.4026, 0.2442, 0.0545};
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = 0;
                for (int j = -2; j <= 2; j++)
                {
                    col += tex2D(_MainTex, i.uv + float2(0, _BlurSize * j)) * weights[j + 2];
                }
                return col;
            }
            ENDCG
        }
    }
}