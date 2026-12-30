# Güvenlik kurallarını siralama_test tablosunda sınar. Depo kökünden: python3 Firebase/kural_testi.py
# Adresler Assets/Resources/siralama_ayar.json'dan okunur (gerçek proje ya da bilgisayardaki taklit sunucu).
import json, subprocess, datetime
g = json.load(open('Assets/Resources/siralama_ayar.json')); K = g['anahtar']
I = (g.get('kimlikAdresi') or 'https://identitytoolkit.googleapis.com/v1/') + 'accounts:'
F = g.get('veriAdresi') or 'https://firestore.googleapis.com/v1/'
D = f"projects/{g['proje']}/databases/(default)/documents"

def c(u, b=None, t=None):
    a = ['curl', '-s', '-g', '-m', '20', '-H', 'Content-Type: application/json'] + (['-H', 'Authorization: Bearer ' + t] if t else []) + (['-d', json.dumps(b)] if b is not None else []) + [u]
    return json.loads(subprocess.run(a, capture_output=True, text=True).stdout or '{}')
def durum(r):
    for x in r if isinstance(r, list) else [r]:
        if 'error' in x: return x['error'].get('status', '?')
    return 'OK'
def giris():
    r = c(I + 'signUp?key=' + K, {'returnSecureToken': True}); return r['idToken'], r['localId']
def yaz(t, uid, donem, h, b, ad='BRICK#1234', ulke='TR', ek=None, zaman=True, kok='siralama_test'):
    f = {'ad': {'stringValue': ad}, 'ulke': {'stringValue': ulke}, 'yukseklik': {'integerValue': str(h)}, 'blok': {'integerValue': str(b)}, **(ek or {})}
    w = {'update': {'name': f'{D}/{kok}/{donem}/oyuncular/{uid}', 'fields': f}}
    if zaman: w['updateTransforms'] = [{'fieldPath': 'guncelleme', 'setToServerValue': 'REQUEST_TIME'}]
    return durum(c(F + D + ':commit', {'writes': [w]}, t))
hata = 0
def T(ad, s, izin):
    global hata; ok = (s == 'OK') == izin and (izin or s == 'PERMISSION_DENIED'); hata += not ok; print('OK  ' if ok else 'HATA', ad, '->', s)

n = datetime.datetime.now(datetime.timezone.utc).date(); gun = datetime.timedelta; pzt = n - gun(n.weekday())
H, A, Y = f'H-{pzt}', f'A-{n.replace(day=1)}', f'Y-{n.replace(month=1, day=1)}'
t, u = giris(); t2, u2 = giris()
try:
    T('hafta', yaz(t, u, H, 12, 40), True); T('ay', yaz(t, u, A, 12, 40), True); T('yıl', yaz(t, u, Y, 12, 40), True)
    T('daha iyi skor', yaz(t, u, H, 50, 160), True); T('aynı gönderim tekrar', yaz(t, u, H, 50, 160), True); T('yalnız küp arttı', yaz(t, u, H, 50, 170), True)
    T('yüksekliği düşürme', yaz(t, u, H, 10, 170), False); T('küpü düşürme', yaz(t, u, H, 50, 20), False)
    T('küpten yüksek kule', yaz(t2, u2, H, 41, 40), False); T('tek sıra kule', yaz(t2, u2, H, 40, 40), True)
    T('1001 kat', yaz(t2, u2, H, 1001, 3000), False); T('5001 küp', yaz(t2, u2, H, 100, 5001), False); T('eksi kat', yaz(t2, u2, H, -1, 50), False)
    T('başkasının skoru', yaz(t2, u, H, 60, 200), False); T('girişsiz', yaz(None, u, H, 60, 200), False)
    T('gelecek hafta', yaz(t2, u2, f'H-{pzt + gun(7)}', 5, 20), False); T('geçen hafta (geç gönderim)', yaz(t2, u2, f'H-{pzt - gun(7)}', 5, 20), True)
    T('3 hafta önce', yaz(t2, u2, f'H-{pzt - gun(21)}', 5, 20), False); T('salı başlayan hafta', yaz(t2, u2, f'H-{pzt + gun(1) - gun(7)}', 5, 20), False)
    T('ayın 2si', yaz(t2, u2, f'A-{n.replace(day=2)}', 5, 20), False); T('bozuk dönem', yaz(t2, u2, 'hepsi', 5, 20), False)
    T('fazla alan', yaz(t2, u2, H, 40, 50, ek={'x': {'integerValue': '1'}}), False); T('sunucu saati yok', yaz(t2, u2, H, 40, 50, zaman=False), False)
    T('yazı olarak skor', yaz(t2, u2, H, 40, 50, ek={'blok': {'stringValue': '50'}}), False); T('başka tablo', yaz(t2, u2, H, 40, 50, kok='baska'), False)
    for a in ('SINAN73', 'SKY KING 7', 'ABC'): T('ad ' + a, yaz(t2, u2, H, 40, 50, ad=a, ulke='DE'), True)
    for a in ('AB', 'sinan', ' SINAN', 'SINAN ', 'COKUZUNBIRAD1', 'A<B>C'): T(f'bozuk ad [{a}]', yaz(t2, u2, H, 40, 50, ad=a), False)
    T('bozuk ülke', yaz(t2, u2, H, 40, 50, ulke='turkiye'), False)

    def sikayet(tk, ben, hedef, ad, d='bekliyor', kimlik=None, tablo='sikayetler_test', ek=None):
        f = {k: {'stringValue': v} for k, v in dict(hedef=hedef, ad=ad, sikayetci=ben, donem=H, durum=d).items()}; f.update(ek or {})
        w = {'update': {'name': f"{D}/{tablo}/{kimlik or hedef + '_' + ben}", 'fields': f}, 'updateTransforms': [{'fieldPath': 'tarih', 'setToServerValue': 'REQUEST_TIME'}]}
        return durum(c(F + D + ':commit', {'writes': [w]}, tk))
    yaz(t2, u2, H, 40, 50, ad='ABC', ulke='DE')
    T('şikâyet', sikayet(t, u, u2, 'ABC'), True); T('aynı şikâyet tekrar', sikayet(t, u, u2, 'ABC'), False); T('olmayan ad', sikayet(t, u, u2, 'BASKA AD'), False)
    T('kendini şikâyet', sikayet(t, u, u, 'BRICK#1234'), False); T('başkası adına', sikayet(t2, u, u2, 'ABC'), False); T('girişsiz şikâyet', sikayet(None, u, u2, 'ABC'), False)
    T('kapalı şikâyet', sikayet(t2, u2, u, 'BRICK#1234', d='bitti'), False); T('şikâyette fazla alan', sikayet(t2, u2, u, 'BRICK#1234', ek={'x': {'stringValue': '1'}}), False)
    T('başka tabloya şikâyet', sikayet(t2, u2, u, 'BRICK#1234', tablo='baska'), False)
    yaz(t2, u2, H, 40, 50, ad='YENI AD', ulke='DE'); T('ad değişince yeniden', sikayet(t, u, u2, 'YENI AD'), True)
    def oku(yol, tk): s = durum(c(F + D + '/' + yol, None, tk)); return 'OK' if s == 'NOT_FOUND' else s
    T('şikâyet okuma', oku(f'sikayetler_test/{u2}_{u}', t), False); T('yasaklı liste okuma', oku('siralama_ayar/yasakli', t), True); T('yasaklı liste girişsiz', oku('siralama_ayar/yasakli', None), False)
    T('yasaklı listeye yazma', durum(c(F + D + ':commit', {'writes': [{'update': {'name': D + '/siralama_ayar/yasakli', 'fields': {}}}]}, t)), False)
    T('silme', durum(c(F + D + ':commit', {'writes': [{'delete': f'{D}/siralama_test/{H}/oyuncular/{u}'}]}, t)), False)
    def sor(alan, ulke=None, tk=t):
        q = {'from': [{'collectionId': 'oyuncular'}], 'orderBy': [{'field': {'fieldPath': alan}, 'direction': 'DESCENDING'}], 'limit': 20}
        if ulke: q['where'] = {'fieldFilter': {'field': {'fieldPath': 'ulke'}, 'op': 'EQUAL', 'value': {'stringValue': ulke}}}
        return durum(c(F + D + f'/siralama_test/{H}:runQuery', {'structuredQuery': q}, tk))
    for a in ('yukseklik', 'blok'): T('dünya ' + a, sor(a), True); T('ülke ' + a + ' (dizin gerekir)', sor(a, 'TR'), True)
    T('girişsiz liste', sor('yukseklik', tk=None), False)
    print('hata =', hata)
finally:
    for x in (t, t2): c(I + 'delete?key=' + K, {'idToken': x})
