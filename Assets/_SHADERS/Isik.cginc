// Yer gösteren küpün görünüşü: oyundaki küp (Isik.shader) ve dükkândaki simge (IsikArayuz.shader) aynı hesabı kullanır.
float4 _Renk, _Renk2;
float _Tur, _Hiz;

float Rast(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

// Nefes: belirdiği anda en parlak, sonra yavaşça söner ve geri gelir
float Nefes(float yas) { return 0.5 + 0.5 * cos(yas * 6.2832 * _Hiz); }

float4 IsikRengi(float2 uv, float yas)
{
    float2 p = min(floor(uv * 12), 11); // 12x12 piksel
    float2 k = min(p, 11 - p);
    float kenar = min(k.x, k.y);        // 0 = en dıştaki piksel
    float cizgi = step(kenar, 0.5);
    float n = Nefes(yas);
    float hale = saturate(1 - kenar / 5); // kenardan içe sönen parlama
    float4 c = float4(_Renk.rgb, lerp(0.3, 0.55, n) + hale * lerp(0.05, 0.3, n));

    if (_Tur > 4.5) // yıldız
    {
        float r = Rast(p);
        float isik = step(0.8, r) * saturate(sin(yas * (3 + r * 5) + r * 40) * 1.5);
        c = float4(lerp(_Renk.rgb, float3(1, 1, 1), isik), 0.72 + isik * 0.28);
    }
    else if (_Tur > 3.5) // gökkuşağı
    {
        float h = frac((p.x + p.y) / 24 - yas * 0.45);
        c = float4(saturate(abs(frac(h + float3(0, 0.667, 0.333)) * 6 - 3) - 1) * 0.85 + 0.15, lerp(0.6, 0.85, n));
    }
    else if (_Tur > 2.5) // ateş
    {
        float adim = floor(yas * 10);
        float boy = 5 + 5 * Rast(float2(p.x, adim)) + 1.5 * sin(p.x * 1.7 + yas * 6);
        float alev = saturate((boy - p.y) / 5);
        c = float4(lerp(_Renk.rgb, _Renk2.rgb, floor(alev * 3) / 3), 0.35 + 0.6 * step(0.01, alev));
    }
    else if (_Tur > 1.5) // tarama
    {
        float bant = 1 - saturate(abs(frac(p.y / 12 - yas * 0.9 + 0.5) - 0.5) * 5);
        c.a = 0.22 + bant * 0.7;
        c.rgb = lerp(_Renk.rgb, _Renk2.rgb, bant);
    }
    else if (_Tur > 0.5) // neon
    {
        float ic = step(abs(kenar - 3), 0.5);
        c.a = 0.16 + ic * lerp(0.3, 0.9, 1 - n);
    }

    float3 cr = _Tur > 3.5 && _Tur < 4.5 ? float3(1, 1, 1) : _Renk2.rgb;
    c.rgb = lerp(c.rgb, cr, cizgi);
    c.a = lerp(c.a, lerp(0.75, 1, n), cizgi);
    return c;
}
