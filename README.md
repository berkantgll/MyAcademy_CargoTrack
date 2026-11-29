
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


