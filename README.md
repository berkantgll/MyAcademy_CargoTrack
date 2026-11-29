
<div align="center">

# 📦 CargoTrack

### ASP.NET Core MVC | N-Layer Architecture | Cargo Management & Tracking System

**CargoTrack**, kargo gönderilerinin oluşturulmasından teslimatına kadar tüm operasyonel süreçleri yöneten, rol bazlı yetkilendirme ve gerçek zamanlı kargo takibi sunan kapsamlı bir kargo yönetim sistemidir.

<br>

![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core_MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

<br>

![Identity](https://img.shields.io/badge/ASP.NET_Core_Identity-512BD4?style=flat-square)
![Mapster](https://img.shields.io/badge/Mapster-2980B9?style=flat-square)
![FluentValidation](https://img.shields.io/badge/FluentValidation-2C3E50?style=flat-square)
![QRCoder](https://img.shields.io/badge/QR_Code-QRCoder-222222?style=flat-square)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=flat-square&logo=bootstrap&logoColor=white)

<br>

**Role-Based Authorization • Cargo Tracking • Delivery Verification • SLA Management • Audit Logging**

</div>

---


## ✨ Proje Hakkında

**CargoTrack**, ASP.NET Core MVC, Entity Framework Core ve SQL Server kullanılarak geliştirilmiş, N-Katmanlı Mimari (N-Layer Architecture) üzerine kurulmuş kapsamlı bir kargo yönetim ve takip sistemidir.

Proje; kargo gönderilerinin oluşturulması, fiyatlandırılması, şubeler arasında transfer edilmesi, dağıtıma çıkarılması, teslimat doğrulaması ve gerektiğinde iade sürecine alınması gibi operasyonel işlemleri tek bir platform üzerinden yönetmeyi amaçlamaktadır.

Sistem, **ASP.NET Core Identity** ile entegre çalışan üç farklı kullanıcı rolüne sahiptir:

- **Admin:** Kargo, şube, transfer merkezi, personel, müşteri, fiyat tarifesi ve operasyonel raporları yönetir.
- **Manager:** Yalnızca sorumlu olduğu şubeye ait kargoları ve operasyonları yönetir. Dağıtım, teslimat doğrulama ve iade işlemlerini gerçekleştirir.
- **User:** Kendi kargolarını görüntüler, gönderi detaylarını takip eder ve profil bilgilerini yönetir.

CargoTrack'in öne çıkan özellikleri arasında **benzersiz takip numarası**, **QR kod ile kargo takibi**, **6 haneli teslimat doğrulaması**, **otomatik iade süreçleri**, **SLA tabanlı tahmini teslimat hesaplamaları**, **dinamik fiyatlandırma** ve **Audit Log ile işlem geçmişi takibi** bulunmaktadır.

Backend tarafında Repository ve Service katmanları kullanılarak iş kuralları, veritabanı işlemleri ve kullanıcı arayüzü birbirinden ayrılmıştır. DTO yapıları, Mapster ve FluentValidation ile veri aktarımı ve doğrulama süreçleri yönetilmektedir.

---


## 🏠 Ana Sayfa ve Kargo Takip Sistemi

CargoTrack, kullanıcıların giriş yapmadan kargo durumlarını sorgulayabildiği, modern ve kullanıcı dostu bir takip arayüzüne sahiptir.

Kullanıcılar kendilerine verilen **benzersiz takip numarasını** arama alanına girerek gönderilerinin güncel durumunu ve kargo hareketlerini görüntüleyebilir.

Kargo takip sistemi üzerinden;

- Kargonun güncel durumu
- Gönderinin çıkış ve varış şubeleri
- Tahmini teslimat tarihi
- Kargonun operasyonel hareket geçmişi
- Teslimat veya iade durumu

gibi bilgilere erişilebilir.

Takip sonuçları, kargo durumlarının kronolojik olarak gösterildiği bir **zaman çizelgesi (Tracking Timeline)** üzerinden sunulmaktadır.

### 🔎 Kargo Takip Ekranı

<img width="1919" height="1079" alt="image" src="https://github.com/user-attachments/assets/1b5258ca-98ba-44dd-b763-082cb694703b" />


### 📦 Kargo Takip Sonucu

<img width="1906" height="1079" alt="image" src="https://github.com/user-attachments/assets/349a87d2-867d-4cd9-9b98-0b1aa5ea9056" />


### 🖨️ Kargo Takip Çıktısı ve PDF

CargoTrack, kullanıcıların kargo takip sonuçlarını yazdırabilmesine veya PDF formatında kaydedebilmesine olanak tanır.

Tarayıcının yazdırma özelliği üzerinden gönderinin takip numarası, güzergâhı, teslimat bilgileri ve hareket geçmişi yazdırılabilir bir düzende sunulmaktadır.

Bu sayede kullanıcılar gönderilerine ait takip bilgilerini dijital olarak saklayabilir veya fiziksel çıktı alabilir.

<img width="1309" height="1005" alt="image" src="https://github.com/user-attachments/assets/40d3508e-e562-450f-b9d5-01bb8de6460c" />

<br>

---


## 📊 Admin Paneli ve Dashboard

CargoTrack'in Admin paneli, kargo operasyonlarının merkezi olarak yönetildiği kapsamlı bir kontrol panelidir.

Yöneticiler; kargo gönderilerini, şubeleri, transfer merkezlerini, müşterileri, personelleri, fiyat tarifelerini ve operasyonel raporları tek bir arayüz üzerinden yönetebilir.

### 📈 Dashboard ve Genel İstatistikler

Admin Dashboard ekranında sistemin operasyonel durumu özetlenmektedir.

Dashboard üzerinden;

- Toplam kargo sayısı
- Aktif ve teslim edilmiş gönderiler
- Teslimat ve iade süreçleri
- Şube ve müşteri istatistikleri
- Güncel operasyonel hareketler

gibi bilgiler takip edilebilmektedir.

Bu yapı, yöneticilerin kargo operasyonlarının genel durumunu tek bir ekran üzerinden değerlendirmesini sağlar.

<img width="1902" height="1079" alt="image" src="https://github.com/user-attachments/assets/1cf4ebee-0c7c-49b1-94c1-e1788b7e2fc1" />

---


## 📦 Kargo Yönetimi

CargoTrack'in Admin paneli üzerinden tüm kargo gönderileri merkezi olarak yönetilebilmektedir.

Yöneticiler, sistemde kayıtlı kargoları görüntüleyebilir, gönderi detaylarını inceleyebilir, yeni kargo oluşturabilir ve gönderilerin operasyonel durumlarını takip edebilir.

### 📋 Kargo Listeleme ve Filtreleme

Kargo yönetim ekranında gönderiler, detaylı bir tablo yapısıyla listelenmektedir.

Bu ekran üzerinden;

- Takip numarasına göre kargo arama
- Gönderi durumuna göre filtreleme
- Gönderi tipine göre filtreleme
- Çıkış ve varış şubelerini görüntüleme
- Gönderici ve alıcı bilgilerini inceleme
- Sayfalama (Pagination) ile kargo kayıtları arasında gezinme
- Kargo detaylarına erişme

işlemleri gerçekleştirilebilmektedir.

<img width="1903" height="1079" alt="5" src="https://github.com/user-attachments/assets/167d7808-078f-4662-9fbb-16b452a41350" />

<br>


### 📸 Yeni Kargo Oluşturma Ekranı

<img width="1900" height="1079" alt="6" src="https://github.com/user-attachments/assets/d4a61582-570e-4b19-9b6d-232396359d42" />

<br>

### 🛡️ Ek Hizmetler ve Gönderi Özeti

Kargo oluşturma ekranında özel paketleme, hediye paketi, sigorta ve kırılabilir gönderi seçenekleri sunulmaktadır.

Sağ taraftaki dinamik gönderi özeti üzerinden seçilen müşteri, güzergâh, teslimat adresi, gönderi tipi, ağırlık ve hacimsel desi bilgileri görüntülenebilir.

<img width="1903" height="1078" alt="7" src="https://github.com/user-attachments/assets/1c239250-f9af-4b5a-93df-6bf9ff42574c" />

---


## 📋 Kargo Detayları ve Operasyonel Durum Yönetimi

CargoTrack, oluşturulan her gönderinin detaylı olarak görüntülenebildiği ve operasyonel süreçlerinin takip edilebildiği kapsamlı bir kargo yönetim altyapısına sahiptir.

### 🔍 Kargo Detay Ekranı

Kargo detay ekranında gönderiye ait bilgiler, güncel operasyonel durum ve hareket geçmişi tek bir arayüz üzerinden görüntülenebilmektedir.

Bu ekranda;

- Benzersiz kargo takip numarası
- Güncel kargo durumu
- Gönderinin oluşturulma tarihi
- Tahmini teslimat tarihi
- Toplam gönderi ücreti
- Çıkış ve varış şubeleri
- Kronolojik kargo hareket geçmişi
- Önceki ve yeni durum bilgileri
- QR kod ile dijital kargo takibi

gibi bilgiler yer almaktadır.

Her kargo hareketi tarih ve açıklama bilgileriyle kaydedilerek gönderinin operasyonel geçmişi takip edilebilir hale getirilmektedir.

### 📸 Kargo Detayları ve Hareket Geçmişi

<img width="1904" height="1079" alt="Ekran görüntüsü 2026-11-29 230039" src="https://github.com/user-attachments/assets/b28eab2a-0b5f-4705-bd70-2db8a2e66a16" />


<br>

### 📱 QR Kod ile Dijital Kargo Takibi

CargoTrack, her gönderi için özel bir QR kod oluşturmaktadır.

Kargo detay ekranında bulunan QR kod okutulduğunda kullanıcı, ilgili gönderinin herkese açık takip sayfasına yönlendirilmektedir.

Bu sistem sayesinde;

- Takip numarası manuel girilmeden kargo sorgulanabilir.
- Gönderinin güncel operasyonel durumu görüntülenebilir.
- Kargo hareket geçmişine erişilebilir.
- Müşteriye ait özel bilgiler herkese açık takip ekranında paylaşılmaz.

QR kod, kargo detay ekranında gönderi bilgileriyle birlikte sunulmaktadır.

---

### 🔄 Kargo Durum Yönetimi

CargoTrack, gönderilerin oluşturulmasından teslimatına veya iadesine kadar geçen tüm operasyonel süreci belirli durumlar üzerinden yönetmektedir.

Kargo yaşam döngüsünde aşağıdaki aşamalar bulunmaktadır:

1. **Created:** Kargo oluşturuldu.
2. **AtOriginBranch:** Kargo çıkış şubesinde.
3. **AtTransferCenter:** Kargo transfer merkezinde.
4. **AtDestinationBranch:** Kargo varış şubesinde.
5. **OutForDelivery:** Kargo dağıtıma çıkarıldı.
6. **Delivered:** Kargo başarıyla teslim edildi.
7. **DeliveryFailed:** Teslimat gerçekleştirilemedi.
8. **ReturnInProgress:** Kargo için iade süreci başlatıldı.
9. **ReturnedToSender:** Kargo göndericiye iade edildi.

### ⚙️ Operasyonel Durum Güncelleme

Admin panelindeki durum yönetimi ekranı üzerinden gönderinin mevcut durumu görüntülenebilir ve sistem kurallarının izin verdiği yeni duruma geçiş yapılabilir.

Durum güncelleme işlemlerinde;

- Kargonun mevcut durumu kontrol edilir.
- Yeni operasyonel durum seçilir.
- İşleme ait açıklama girilebilir.
- İşlemi gerçekleştiren personel seçilebilir.
- Geçersiz durum geçişleri backend tarafında engellenir.
- Başarılı durum değişiklikleri kargo hareket geçmişine kaydedilir.

Bu yapı sayesinde gönderilerin operasyonel yaşam döngüsü kontrollü ve izlenebilir şekilde yönetilmektedir.

### 📸 Kargo Durumunu Değiştir

<img width="1919" height="1079" alt="9" src="https://github.com/user-attachments/assets/7861400a-3133-41aa-b40a-c676ce9032ef" />

---


## 📊 Operasyon Raporları ve Performans Analizi

CargoTrack, kargo operasyonlarının performansını analiz etmek ve yöneticilerin operasyonel süreçleri takip edebilmesini sağlamak amacıyla kapsamlı bir raporlama sistemi sunmaktadır.

Admin panelindeki **Operasyon Raporları** ekranı üzerinden gönderi istatistikleri, teslimat performansı, şube verimliliği ve personel faaliyetleri tek bir merkezden incelenebilmektedir.

### 📈 Genel İstatistikler ve SLA Performansı

Operasyon raporlarında aşağıdaki temel göstergeler bulunmaktadır:

- Toplam kargo sayısı
- Aktif ve teslim edilmiş gönderiler
- Geciken kargo sayısı
- Genel teslimat oranı
- Zamanında teslimat oranı
- İade oranı
- Ortalama teslimat süresi
- Aktif şube ve personel sayısı

**SLA (Service Level Agreement)** kapsamında gönderilerin tahmini teslimat tarihleri ile gerçekleşen teslimat süreleri karşılaştırılmaktadır.

Tahmini teslimat süresi geçmiş ve henüz tamamlanmamış gönderiler geciken kargo olarak değerlendirilirken, zamanında gerçekleştirilen teslimatlar ayrı bir performans göstergesi olarak raporlanmaktadır.

### 📉 Kargo Trafiği ve Durum Dağılımı

Raporlama ekranında son 7 günlük kargo trafiği grafiksel olarak sunulmaktadır.

Bunun yanında gönderilerin mevcut durumları, toplam kargo sayısına göre dağılımlarıyla birlikte görüntülenmektedir.

Bu sayede yöneticiler operasyonel yoğunluğu ve gönderilerin hangi aşamalarda bulunduğunu kolayca analiz edebilmektedir.

### 📸 Operasyon Raporları Dashboard

<img width="1901" height="1079" alt="10" src="https://github.com/user-attachments/assets/2874e32b-e868-474a-90cb-a1af2916a782" />

<br>

### 🏢 Şube Bazlı Performans Analizi

CargoTrack, şubelerin operasyonel performansını değerlendirmek için detaylı raporlama seçenekleri sunmaktadır.

Şube performans raporlarında;

- En fazla kargo gönderen şubeler
- En fazla başarılı teslimat gerçekleştiren şubeler
- Şubeye göre toplam gönderi sayısı
- Teslim edilen ve iade edilen kargolar
- Şube bazlı geciken gönderi sayıları
- Günlük operasyonel işlem hacmi
- Sonuçlanmış gönderiler üzerinden teslimat başarı oranı

gibi bilgiler görüntülenebilmektedir.

Ayrıca **En Fazla Geciken Kargoya Sahip Şubeler** raporu ile teslimat süresini aşan gönderiler şube bazında analiz edilebilmektedir.

### 👨‍💼 Personel Performansı ve Günlük İşlem Hacmi

Operasyon raporlarında personellerin gerçekleştirdiği teslimatlar ve başarısız teslimat denemeleri takip edilebilmektedir.

Personel performans raporlarında;

- Başarılı teslimat sayıları
- Başarısız teslimat denemeleri
- Günlük operasyonel işlem sayıları

gibi veriler görüntülenmektedir.

Bu yapı, şubelerdeki operasyonel iş yükünün ve personel faaliyetlerinin değerlendirilmesini sağlamaktadır.

### 📸 Şube ve Personel Performans Raporları

<img width="1905" height="1079" alt="11" src="https://github.com/user-attachments/assets/ec28bc81-aa4f-4f37-8d5a-6fe5d39604e5" />

<br>

### 🖨️ Rapor Yazdırma

Operasyon Raporları ekranında bulunan **Raporu Yazdır** seçeneği ile raporlar yazdırılabilir veya tarayıcı üzerinden PDF olarak kaydedilebilir.

Bu özellik, operasyonel verilerin arşivlenmesini ve paylaşılmasını kolaylaştırmaktadır.

<img width="1275" height="900" alt="12" src="https://github.com/user-attachments/assets/27b5fb13-6c76-4375-b015-77dfc87df0d6" />

---


## 🏢 Şube ve Transfer Merkezi Yönetimi

CargoTrack, kargo operasyonlarının farklı lokasyonlarda yönetilmesini sağlamak amacıyla şube ve transfer merkezi yönetim sistemine sahiptir.

Admin paneli üzerinden şubeler ve transfer merkezleri oluşturulabilir, mevcut kayıtlar güncellenebilir ve operasyonel durumları takip edilebilir.

### 🏬 Şube Yönetimi

Şube Yönetimi ekranı üzerinden sistemde kayıtlı tüm şubeler merkezi olarak yönetilmektedir.

Bu ekran üzerinden;

- Yeni şube oluşturma
- Şube adı, kodu, şehir ve iletişim bilgilerini düzenleme
- Aktif ve pasif şubeleri görüntüleme
- Şube adına veya şehre göre arama
- Şube kayıtlarını silme
- Toplam, aktif ve pasif şube sayılarını takip etme
- Hizmet verilen şehir sayısını görüntüleme

işlemleri gerçekleştirilebilmektedir.

Şubelerin kendilerine ait benzersiz kodları bulunmaktadır. Bu yapı, şubelerin operasyonel süreçlerde birbirinden ayrılmasını sağlamaktadır.

Yeni oluşturulan şubeler başlangıçta pasif olarak tanımlanabilmekte ve ilgili şubeye daha sonra bir müdür atanabilmektedir.

### 📸 Şube Yönetimi Ekranı

<img width="1900" height="1079" alt="13" src="https://github.com/user-attachments/assets/d74cc67f-aa7b-46f4-b1b2-ac5ed75badb7" />

<br>

### 🚚 Transfer Merkezi Yönetimi

CargoTrack, gönderilerin şubeler arasındaki taşıma süreçlerinde kullanılmak üzere transfer merkezlerinin yönetilmesini desteklemektedir.

Admin panelindeki Transfer Merkezi Yönetimi ekranı üzerinden;

- Yeni transfer merkezi oluşturma
- Transfer merkezi kodu ve adını belirleme
- Transfer merkezinin bulunduğu şehri tanımlama
- İletişim bilgilerini yönetme
- Mevcut transfer merkezlerini düzenleme
- Transfer merkezi kayıtlarını silme
- Aktif ve pasif merkezleri takip etme
- Hizmet verilen şehir sayılarını görüntüleme

işlemleri gerçekleştirilebilmektedir.

Transfer merkezleri, kargoların çıkış şubesinden varış şubesine taşınması sırasında kullanılan lojistik operasyon noktalarını temsil etmektedir.

### 📸 Transfer Merkezi Yönetimi Ekranı

<img width="1919" height="1079" alt="14" src="https://github.com/user-attachments/assets/9d1e4567-449b-4ebd-9ef1-8863ba834d4b" />

---


## 👨‍💼 Müdür Atamaları ve Personel Yönetimi

CargoTrack, kullanıcıların rol bazlı yetkilendirilmesini ve çalışanların şubelere atanmasını sağlayan kapsamlı bir personel yönetim altyapısına sahiptir.

Admin paneli üzerinden kullanıcı rolleri, şube müdürü atamaları ve operasyonel personel kayıtları merkezi olarak yönetilebilmektedir.

### 🔐 Kullanıcı Rolleri ve Şube Müdürü Atamaları

CargoTrack, **ASP.NET Core Identity** altyapısını kullanarak üç farklı kullanıcı rolünü desteklemektedir:

- **Admin:** Sistemin tüm yönetim ve operasyonel işlemlerini gerçekleştirebilir.
- **Manager:** Yalnızca sorumlu olduğu şubenin kargolarını ve operasyonlarını yönetebilir.
- **User:** Kendi gönderilerini ve hesap bilgilerini görüntüleyebilir.

**Müdür ve Kullanıcı Yönetimi** ekranı üzerinden;

- Sistemde kayıtlı kullanıcıları listeleme
- Kullanıcıları e-posta adresine göre arama
- Kullanıcıların mevcut rollerini görüntüleme
- Kullanıcılara Manager veya User rolü atama
- Manager rolündeki kullanıcıları belirli şubelere bağlama
- Kullanıcıların rol ve şube atamalarını güncelleme
- Yönetici hesabının yetkisiz rol değişikliklerine karşı korunması

işlemleri gerçekleştirilmektedir.

Şube müdürlerinin erişim yetkileri, kullanıcıya atanan şube üzerinden belirlenmektedir.

Bu yapı sayesinde **Manager rolündeki kullanıcıların farklı şubelere ait operasyonel verilere erişimi backend tarafında engellenmektedir.**

### 📸 Müdür ve Kullanıcı Yönetimi

<img width="1903" height="1079" alt="15" src="https://github.com/user-attachments/assets/21365791-9b37-483c-9a3e-512d94951471" />

<br>

### 👥 Personel Yönetimi

CargoTrack, şubelerde görev yapan operasyonel çalışanların merkezi olarak yönetilebilmesini sağlamaktadır.

Admin panelindeki Personel Yönetimi ekranı üzerinden;

- Yeni personel oluşturma
- Personel bilgilerini görüntüleme ve güncelleme
- Personellere benzersiz çalışan kodu tanımlama
- Çalışanları belirli şubelere atama
- Aktif ve pasif personelleri görüntüleme
- Personel kayıtlarını silme
- İsim, personel kodu veya telefon numarasına göre arama
- Şubeye ve personel durumuna göre filtreleme

işlemleri gerçekleştirilebilmektedir.

### 📊 Personel İstatistikleri

Personel Yönetimi ekranında çalışanlara ait temel istatistikler de sunulmaktadır:

- Toplam personel sayısı
- Aktif personel sayısı
- Pasif personel sayısı
- Personel bulunan şube sayısı

Bu yapı sayesinde yöneticiler çalışanların şube dağılımını ve aktiflik durumlarını tek bir ekran üzerinden takip edebilmektedir.

### 📸 Personel Yönetimi Ekranı

<img width="1902" height="1079" alt="16" src="https://github.com/user-attachments/assets/48bada24-121f-4edb-9765-128a4662d807" />

---


## 💰 Fiyatlandırma Yönetimi ve Desi Hesaplama

CargoTrack, gönderi ücretlerinin güzergâh, gönderi tipi, ağırlık, hacimsel desi ve ek hizmetlere göre hesaplanmasını sağlayan dinamik bir fiyatlandırma altyapısına sahiptir.

Admin paneli üzerinden farklı şehirler ve gönderi tipleri için özel fiyat tarifeleri oluşturulabilir, mevcut tarifeler güncellenebilir ve aktiflik durumları yönetilebilir.

### 📋 Fiyat Tarifesi Yönetimi

Fiyatlandırma Yönetimi ekranı üzerinden;

- Yeni fiyat tarifesi oluşturma
- Çıkış ve varış şehirlerine göre güzergâh tanımlama
- Standart veya acil gönderi tipi belirleme
- Başlangıç ücreti tanımlama
- Kg / desi başına ücret belirleme
- Ek hizmet fiyatlarını yönetme
- Mevcut tarifeleri görüntüleme, düzenleme ve silme
- Aktif ve pasif tarifeleri takip etme
- Güzergâha, gönderi tipine ve duruma göre filtreleme

işlemleri gerçekleştirilebilmektedir.

Her fiyat tarifesi belirli bir güzergâh ve gönderi tipi için tanımlanmaktadır. Böylece farklı şehirler arasındaki gönderiler için ayrı ücretlendirme kuralları uygulanabilmektedir.

### 📸 Fiyatlandırma Yönetimi Ekranı

<img width="1904" height="1079" alt="17" src="https://github.com/user-attachments/assets/d970ba5c-aa07-4147-9313-606a4f2bae8e" />

<br>

### ➕ Yeni Fiyat Tarifesi Oluşturma

Yeni Fiyat Tarifesi ekranında gönderi ücretlerini belirleyen temel parametreler tanımlanmaktadır.

Tarife oluşturma sırasında aşağıdaki bilgiler girilmektedir:

- Çıkış şehri
- Varış şehri
- Gönderi tipi (Standard / Urgent)
- Başlangıç ücreti
- Kg / desi başına ücret
- Özel paketleme ücreti
- Hediye paketi ücreti
- Sigorta ücreti

Bu yapı sayesinde fiyat tarifeleri uygulama koduna sabitlenmeden yönetim paneli üzerinden güncellenebilmektedir.

### 📸 Yeni Fiyat Tarifesi Ekranı

<img width="1919" height="1079" alt="18" src="https://github.com/user-attachments/assets/bc8e44c1-f311-4670-989e-9968c4d885db" />

<br>

### 📐 Hacimsel Desi Hesaplama

CargoTrack, kargo oluşturma sırasında gönderinin fiziksel ağırlığını ve paket ölçülerini dikkate alarak hacimsel desi değerini hesaplamaktadır.

**Hacimsel Desi Formülü:**

\[
Desi = \frac{En \times Boy \times Yükseklik}{3000}
\]

Paket ölçüleri santimetre cinsinden alınmaktadır.

Fiyatlandırma hesabında fiziksel ağırlık ile hacimsel desi karşılaştırılarak ücretlendirmeye esas ağırlık belirlenmektedir.

### 🧮 Dinamik Kargo Ücreti

Gönderinin toplam ücreti; ilgili güzergâh için tanımlanan başlangıç ücreti, ücretlendirmeye esas ağırlık ve seçilen ek hizmetler üzerinden hesaplanmaktadır.

Bu sayede standart ve acil gönderiler için farklı fiyat tarifeleri uygulanabilmekte, sigorta veya özel paketleme gibi ek hizmetler toplam ücrete dahil edilebilmektedir.

Fiyatlandırma hesaplamaları backend tarafında gerçekleştirilerek kullanıcı arayüzünden bağımsız şekilde yönetilmektedir.

---


## 🔐 Audit Log ve İşlem Kayıtları

CargoTrack, sistem üzerinde gerçekleştirilen kritik işlemlerin kayıt altına alınmasını sağlayan bir **Audit Logging** altyapısına sahiptir.

Bu yapı sayesinde yöneticiler, uygulama içerisinde gerçekleştirilen işlemleri ve veri değişikliklerini merkezi bir ekran üzerinden inceleyebilmektedir.

### 📋 Sistem İşlem Geçmişi

Admin panelindeki **İşlem Kayıtları** ekranında oluşturma, güncelleme ve silme gibi işlemler kronolojik olarak listelenmektedir.

Her işlem kaydında aşağıdaki bilgiler tutulmaktadır:

- **İşlem Tarihi:** İşlemin gerçekleştirildiği tarih ve saat
- **İşlemi Yapan:** İşlemi gerçekleştiren kullanıcı
- **İşlem Türü:** Create, Update veya Delete
- **Varlık / Kayıt:** İşlem yapılan Entity ve kayıt kimliği
- **Açıklama:** Gerçekleştirilen işlemin açıklaması
- **Değişiklik Detayları:** Kaydedilen önceki ve yeni değerler

### 🔎 Veri Değişikliklerinin İncelenmesi

Audit Log sistemi, desteklenen işlemlerde veri değişikliklerinin önceki ve sonraki durumlarının incelenebilmesini sağlamaktadır. Operasyonel bilgiler kayıt geçmişi üzerinden takip edilebilmektedir.

Kişisel veya hassas bilgilerin gereksiz şekilde çoğaltılmaması amacıyla bazı kayıt türlerinde yalnızca işlem bilgileri ve değişen alanların adları saklanmaktadır.

### 🗂️ Audit Log Kapsamı

CargoTrack'te aşağıdaki temel işlemler için denetim kayıtları oluşturulmaktadır:

- Kargo oluşturma ve operasyonel durum değişiklikleri
- Şube yönetimi işlemleri
- Müşteri kayıt işlemleri
- Personel yönetimi işlemleri
- Adres yönetimi işlemleri
- Fiyat tarifesi oluşturma ve güncelleme
- Kullanıcı hesabı oluşturma
- Kullanıcı profil bilgilerini güncelleme

### 📊 İşlem Kayıtları ve Sayfalama

İşlem geçmişi, sayfalama yapısıyla görüntülenmektedir.

Yöneticiler toplam işlem kaydı sayısını, mevcut sayfada görüntülenen kayıtları ve toplam sayfa sayısını takip edebilmektedir.

Bu yapı sayesinde sistemdeki işlem geçmişi düzenli ve incelenebilir bir biçimde sunulmaktadır.

### 📸 Audit Log — Sistem İşlem Geçmişi

<img width="1902" height="1079" alt="19" src="https://github.com/user-attachments/assets/606219db-c08e-4f98-b5ec-0f58341656d8" />

---

