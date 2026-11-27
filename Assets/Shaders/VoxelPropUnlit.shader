Shader "KaraKilic/VoxelPropUnlit"
{
    Properties
    {
        _MainTex ("Diffuse", 2D) = "white" {}
        _EmissiveTex ("Emissive", 2D) = "black" {}
        _Tint ("Night Tint", Color) = (0.24, 0.20, 0.24, 1)
        _EmissiveTint ("Warm Amber Emissive Tint", Color) = (0.90, 0.56, 0.20, 1)
        _EmissiveBoost ("Emissive Boost", Float) = 0.65
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _EmissiveTex;
            float4 _MainTex_ST;
            fixed4 _Tint;
            fixed4 _EmissiveTint;
            float _EmissiveBoost;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float shade : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                float3 n = normalize(UnityObjectToWorldNormal(v.normal));
                o.shade = saturate(dot(n, normalize(float3(0.35, 0.70, -0.62))) * 0.45 + 0.50);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed3 diff = tex2D(_MainTex, i.uv).rgb * _Tint.rgb * i.shade;
                // Convert bright white/cyan building windows into cozy dim Istanbul amber yellow!
                fixed3 rawEmi = tex2D(_EmissiveTex, i.uv).rgb;
                fixed lum = dot(rawEmi, fixed3(0.299, 0.587, 0.114));
                fixed3 warmEmi = lerp(rawEmi, _EmissiveTint.rgb * lum, 0.78) * _EmissiveBoost;
                return fixed4(diff + warmEmi, 1.0);
            }
            ENDCG
        }
    }
}
