# Sıfırdan Oyun Yapma Rehberi: Unity + Claude

## Genel mantık

İki araç kullanıyoruz, ikisi de farklı iş yapıyor:

- **Claude** → kodu yazan taraf. Ona ne istediğini söylersin, sana C# kodu yazar.
- **Unity** → oyunun içinde yaşadığı program. Görselleri, sesleri, kodu burada bir araya getirirsin.

Otomatik bir bağlantı kurmuyoruz — Claude'dan aldığın kodu elinle Unity'ye taşıyorsun (kopyala-yapıştır). Biraz daha manuel ama tamamen ücretsiz.

## 1. Claude hesabı aç

1. claude.ai'a git (ya da telefonda Claude uygulamasını indir)
2. E-posta ile ücretsiz hesap oluştur — kredi kartı istemiyor
3. Alttaki kutuya soru/istek yazıp gönderirsin, cevap gelir
4. Kod istediğinde cevap içinde gri bir kutu (kod bloğu) çıkar; sağ üstündeki kopyala ikonuyla alırsın

## 2. Unity'yi kur

1. unity.com/download adresinden **Unity Hub**'ı indir ve kur
2. Unity Hub'ı aç → **Installs** sekmesi → bir Unity sürümü kur ("LTS" yazan sürümü seç, en kararlı olanı)
3. **Projects** sekmesi → **New Project** → **2D** şablonunu seç → proje adı ver → oluştur

## 3. Ekranı tanı

Proje açılınca birkaç pencere göreceksin, her biri ayrı görev yapıyor:

- **Scene** — oyunu inşa ettiğin alan, objeleri buraya yerleştirirsin
- **Game** — Play'e basınca oyuncunun göreceği ekran
- **Hierarchy** — sahnedeki her objenin listesi
- **Project** — bilgisayarındaki tüm dosyaların (görsel, script, ses) durduğu klasör
- **Inspector** — seçtiğin objenin tüm ayarlarının göründüğü panel
- **Console** — hata ve uyarı mesajları burada çıkar; bir şey bozulunca ilk bakılacak yer burası

## 4. Kendi çizimini ekle

1. PNG dosyanı bilgisayarından **Project** penceresindeki Assets klasörüne sürükle
2. Görsele tıkla, Inspector'da **Texture Type** kısmından **Sprite (2D and UI)** seç, **Apply**'a bas
3. Görseli Project'ten Scene'e sürükle — otomatik bir obje olarak sahneye yerleşir
4. Yürüme gibi çok kareli bir animasyon varsa, Sprite Editor ile tek görseli karelere bölebilirsin

Bu adıma AI hiç karışmıyor — tamamen senin elinde.

## 5. İlk kodu yazdır ve bağla

1. Claude'a net bir istek yaz. Örnek: *"Unity C# ile ok tuşlarıyla hareket eden basit bir 2D karakter script'i yaz."*
2. Gelen kodu kopyala
3. Unity'de Project penceresinde sağ tık → **Create > C# Script**, isim ver — bu isim Claude'un kodun içine yazdığı sınıf adıyla AYNI olmalı (örn. ikisi de "PlayerMovement")
4. Script'e çift tıkla, açılan editöre kodu yapıştır, kaydet
5. Script dosyasını Hierarchy'deki karakterinin üzerine sürükle — artık o objeye eklenmiş olur
6. Play'e bas, dene

## 6. Hata çıkarsa

1. Console'daki kırmızı satıra tıkla, tam hata mesajını oku
2. Mesajı olduğu gibi kopyala, Claude'a yapıştır: *"Bu hatayı alıyorum, düzelt: [hata metni]"*
3. Düzeltilmiş kodu al, script dosyasına eskisinin üzerine yapıştır, kaydet, tekrar dene

Bu döngü — iste, yapıştır, test et, hata varsa düzelttir — projenin sonuna kadar aynı şekilde tekrarlanır.

## 7. Puan / kazanma / kaybetme / reset

Tek bir merkezi script yeterli: **GameManager**. Skor, "kazandın" ekranı, "kaybettin" ekranı, "tekrar dene" butonu hep oradan yönetilir.

Önce Unity'de elle hazırlaman gerekenler:
- Boş bir GameObject oluştur, adını "GameManager" yap
- Hierarchy'de sağ tık → **UI > Canvas**, altına iki panel ekle: biri "Kazandın", biri "Kaybettin" (ikisi de başta gizli dursun)
- Panellerin içine bir "Tekrar Dene" butonu koy

Sonra Claude'a şunu yazdır: *"Skor tutan, oyuncu belirli objeye değince kazandıran, can 0 olunca kaybettiren, 'Tekrar Dene' butonuna basınca sahneyi baştan başlatan bir GameManager script'i yaz."* Kodu 5. adımdaki gibi ekleyip bağlarsın.

## Genel döngü (her yeni özellik için aynısı)

1. Ne istediğini küçük bir parça halinde net söyle (hepsini birden isteme)
2. Kodu Unity'ye taşı, ilgili objeye bağla
3. Test et, bozulursa hatayı Claude'a geri götür

Bunu tekrarlayarak, kod hiç yazmadan, tamamen kendi görsellerinle küçük bir oyunu ortaya çıkarırsın.

**Not:** Sadece kod için değil, Unity arayüzünde anlamadığın herhangi bir şey için de ("bu panel ne işe yarıyor" gibi) Claude'a sorabilirsin.
