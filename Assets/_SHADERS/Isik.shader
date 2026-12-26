Shader "Builder/Isik"
{
    Properties
    {
        _Renk ("Renk", Color) = (1, 0.78, 0.2, 1)
        _Renk2 ("Kenar rengi", Color) = (1, 0.97, 0.75, 1)
        _Tur ("0 nefes, 1 neon, 2 tarama, 3 ates, 4 gokkusagi, 5 yildiz", Float) = 0
        _Hiz ("Saniyede nefes", Float) = 1.1
        [HideInInspector] _Basla ("Belirdigi an", Float) = 0
    }
    SubShader
    {
        // Küçülüp büyüme küpün kendi merkezine göre: küpler tek ağda birleştirilmesin
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "DisableBatching" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Isik.cginc"
            float _Basla;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float yas : TEXCOORD1; };
            v2f vert(appdata_base v)
            {
                v2f o;
                o.yas = max(0, _Time.y - _Basla);
                // Belirirken hızla açılır, sonra nefes alır; gerçek küpten hiç büyük olmaz
                float boy = lerp(0.6, 1, smoothstep(0, 0.12, o.yas)) * lerp(0.88, 0.99, Nefes(o.yas));
                o.pos = UnityObjectToClipPos(float4(v.vertex.xyz * boy, 1));
                o.uv = v.texcoord.xy;
                return o;
            }
            float4 frag(v2f i) : SV_Target { return IsikRengi(i.uv, i.yas); }
            ENDCG
        }
    }
}
