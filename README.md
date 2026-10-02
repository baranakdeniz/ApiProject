# Yummy - Restoran Yönetim Web API 🍔

Bu proje, bir restoranın yemek menülerini, kategorilerini ve rezervasyonlarını yönetmek için geliştirilmiş kurumsal bir backend sistemidir.

## 🏗️ Mimari Yapı
Proje, sürdürülebilirlik ve test edilebilirlik ilkeleri doğrultusunda **Katmanlı Mimari (N-Tier Architecture)** kullanılarak geliştirilmiştir:
- **Core Layer:** Entity ve temel interface tanımları.
- **DataAccess Layer:** Entity Framework Core ile veritabanı işlemleri.
- **Business Layer:** İş mantığı ve validasyonlar.
- **WebAPI Layer:** Dış dünyaya sunulan RESTful servisler.

- ### 🤖 Yapay Zeka Desteği
Proje, kullanıcılara interaktif bir deneyim sunmak için gelişmiş yapay zeka modelleriyle entegre edilmiştir:
- **ChatGPT API:** Restoran rezervasyonları ve genel sorular için doğal dil işleme desteği.
- **Hugging Face:** Menü içerikleri ve yemek önerileri için özelleştirilmiş NLP modelleri.
- **Anlık Chatbot:** SignalR veya Web API üzerinden çalışan, düşük gecikmeli chatbot arayüzü.
- 
## 🛠️ Kullanılan Teknolojiler
- **Programlama Dili:** C#
- **Framework:** .NET Core / ASP.NET Web API
- **ORM:** Entity Framework Core
- **Veritabanı:** MS SQL Server 
- **Dokümantasyon:** Swagger

## 🚀 Başlangıç
Projeyi yerelinizde çalıştırmak için:
1. Depoyu klonlayın.
2. `appsettings.json` dosyasındaki ConnectionString'i düzenleyin.
3. `Update-Database` komutu ile veritabanını oluşturun.