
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

---

