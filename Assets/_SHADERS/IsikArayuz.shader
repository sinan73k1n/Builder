// Dükkândaki örnek küp: Isik.shader'ın kaydırılan listede kırpılan hâli
Shader "Builder/IsikArayuz"
{
    Properties
    {
        [PerRendererData] _MainTex ("Desen", 2D) = "white" {}
        _Renk ("Renk", Color) = (1, 1, 1, 1)
        _Renk2 ("Kenar rengi", Color) = (1, 1, 1, 1)
        _Tur ("Tur", Float) = 0
        _Hiz ("Hiz", Float) = 1.1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #include "Isik.cginc"
            float4 _ClipRect;
            struct giren { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 renk : COLOR; float2 uv : TEXCOORD0; float2 yer : TEXCOORD1; };
            v2f vert(giren v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.renk = v.color;
                o.uv = v.uv;
                o.yer = v.vertex.xy;
                return o;
            }
            float4 frag(v2f i) : SV_Target
            {
                float4 c = IsikRengi(i.uv, _Time.y) * i.renk;
                #ifdef UNITY_UI_CLIP_RECT
                c.a *= UnityGet2DClipping(i.yer, _ClipRect);
                #endif
                return c;
            }
            ENDCG
        }
    }
}
