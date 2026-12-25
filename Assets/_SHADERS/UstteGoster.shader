// Kulenin arkasında kalan şeyi göstermek için düz renk.
// _ZTest: 8 = hep üstte (denge izi) · 5 = yalnız bir şeyin arkasındayken (hayalet küp)
Shader "Builder/UstteGoster"
{
    Properties
    {
        _Color ("Renk", Color) = (1,1,1,1)
        [Toggle] _Daire ("Daire (kenarı beyaz)", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 8
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Daire;
                float _ZTest;
                float _Cull;
            CBUFFER_END
            struct Girdi { float4 yer : POSITION; float2 uv : TEXCOORD0; };
            struct Ara { float4 yer : SV_POSITION; float2 uv : TEXCOORD0; };
            Ara vert(Girdi g)
            {
                Ara a;
                a.yer = TransformObjectToHClip(g.yer.xyz);
                a.uv = g.uv * 2 - 1;
                return a;
            }
            half4 frag(Ara a) : SV_Target
            {
                half4 c = _Color;
                if (_Daire > 0.5)
                {
                    float r = length(a.uv);
                    float y = max(fwidth(r), 0.001);
                    c.rgb = lerp(c.rgb, half3(1,1,1), smoothstep(0.68 - y, 0.68 + y, r));
                    c.a *= 1 - smoothstep(1 - 2 * y, 1, r);
                }
                return c;
            }
            ENDHLSL
        }
    }
}
