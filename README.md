# Hannibal Stealer — Malware Analiz Örneği (Eğitim Amaçlı)

> **UYARI / DISCLAIMER**
> Bu depo, bilgi çalan kötü amaçlı yazılımların (info-stealer) çalışma
> mantığını **savunma ve eğitim amacıyla** belgelemek için oluşturulmuştur.
> Burada **derleme, kurulum, yapılandırma veya çalıştırma talimatı yer almaz**
> ve hiçbir şekilde gerçek bir hedefte kullanılması amaçlanmamıştır.
>
> Bu tür yazılımların yetkisiz olarak kullanılması, dağıtılması veya başka
> kişilerin sistemlerinde çalıştırılması **birçok ülkede suçtur**. Sorumluluk
> tamamen kullanan kişiye aittir. Yalnızca size ait, izole bir laboratuvar
> ortamında ve yasalara uygun şekilde inceleyin.

---

## Bu depo nedir?

Bu, bir **bilgi-çalan (info-stealer)** ailesine ait örnek bir kod tabanının,
güvenlik araştırması ve **blue-team (savunma)** eğitimi için referans olarak
saklandığı **private** bir arşivdir.

Amaç:

- Stealer ailelerinin tipik mimarisini **yüksek seviyede** anlamak
- Bu davranışları tespit edebilecek **algılama kuralları** geliştirmek
- Saldırgan tekniklerini **MITRE ATT&CK** çerçevesine oturtmak

Bu depo bir "nasıl yapılır" rehberi **değildir**. Operasyonel detaylar,
yapılandırma değerleri ve dağıtım yöntemleri bilinçli olarak hariç bırakılmıştır.

---

## Yüksek seviyeli davranış (savunma bakışı)

Bu tür stealer'lar genel olarak şu kategorilerde veri hedefler. Aşağıdaki
liste **tespit ve önleme** amaçlıdır; uygulama ayrıntısı içermez.

| Kategori | Savunma açısından izlenmesi gereken |
|----------|--------------------------------------|
| Tarayıcı verileri | Tarayıcı profil/SQLite dosyalarına olağan dışı erişim |
| Kripto cüzdanlar | Cüzdan uzantısı / `wallet` klasörlerine erişim |
| Mesajlaşma uygulamaları | Oturum/token dosyalarının kopyalanması |
| Oyun platformları | Oturum dosyalarına erişim |
| Pano (clipboard) | Pano içeriğinin sürekli izlenmesi / değiştirilmesi |
| Sızdırma (exfiltration) | Bilinmeyen uç noktalara giden toplu/şifreli trafik |

> Bu satırlar, EDR/SIEM tarafında **hangi davranışların alarm üretmesi
> gerektiğini** belirlemek için bir kontrol listesidir.

---

## MITRE ATT&CK eşlemesi (örnek)

| Taktik | Teknik (örnek) |
|--------|----------------|
| Credential Access | T1555 Credentials from Password Stores |
| Credential Access | T1539 Steal Web Session Cookie |
| Collection | T1115 Clipboard Data |
| Collection | T1005 Data from Local System |
| Discovery | T1082 System Information Discovery |
| Exfiltration | T1041 Exfiltration Over C2 Channel |

---

## Tespit ve önleme

### Sigma (kavramsal örnek)

```yaml
title: Olası Tarayıcı Kimlik Bilgisi Deposu Erişimi
status: experimental
description: Tarayıcı profil veritabanlarına bilinmeyen süreçlerin erişimi
logsource:
  category: file_access
  product: windows
detection:
  selection:
    TargetFilename|contains:
      - '\User Data\'
      - 'Login Data'
      - 'cookies.sqlite'
  filter:
    Image|contains:
      - 'chrome.exe'
      - 'firefox.exe'
  condition: selection and not filter
level: high
```

### YARA (kavramsal örnek)

```yara
rule Generic_InfoStealer_Behavior_Indicators
{
    meta:
        description = "Egitim amacli; jenerik stealer gostergeleri"
        author = "defensive-research"
    strings:
        $s1 = "Login Data" ascii wide
        $s2 = "wallet" ascii wide nocase
        $s3 = "clipboard" ascii wide nocase
    condition:
        2 of ($s*)
}
```

> Bu kurallar **kavramsaldır** ve doğrudan üretim ortamında kullanılmadan önce
> kendi ortamınıza göre test edilip ayarlanmalıdır.

---

## Sorumlu kullanım

- Yalnızca **kendinize ait**, internete kapalı, izole bir analiz laboratuvarı kullanın.
- Örnekleri başkalarıyla paylaşmayın; depo **private** kalmalıdır.
- Bulgularınızı yalnızca savunma amacıyla (tespit, farkındalık, raporlama) kullanın.
- Şüpheli bir saldırıyla karşılaştıysanız yerel CERT/yetkililere bildirin.

---

## Lisans / Notlar

Bu arşiv eğitim ve savunma araştırması içindir. İçeriğin kötüye kullanımından
doğacak her türlü sorumluluk kullanıcıya aittir.
