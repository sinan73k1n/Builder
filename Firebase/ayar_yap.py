# Firebase'den inen google-services.json'dan oyunun okuduğu ayarı yazar. Depo kökünden:
#   python3 Firebase/ayar_yap.py ~/Downloads/google-services.json
# Çıktı (Assets/Resources/siralama_ayar.json) depoya girmez; bu dosya yoksa sıralama oyunda görünmez.
import json, sys
g = json.load(open(sys.argv[1])); paket = 'com.S7SOFTWARE.Builder'
istemci = [c for c in g['client'] if c['client_info']['android_client_info']['package_name'] == paket]
if not istemci: sys.exit('Bu dosya Builder için değil: ' + ', '.join(c['client_info']['android_client_info']['package_name'] for c in g['client']))
json.dump({'proje': g['project_info']['project_id'], 'anahtar': istemci[0]['api_key'][0]['current_key']}, open('Assets/Resources/siralama_ayar.json', 'w'), indent=2)
print('yazıldı:', g['project_info']['project_id'])
