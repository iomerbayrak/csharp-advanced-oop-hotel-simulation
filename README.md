# C# Advanced OOP & Hotel Simulation

Bu depo, C# üzerinde **Nesne Yönelimli Programlamanın (OOP)** temel ve ileri seviye kavramlarını gerçekçi senaryolar ve bir **Otel Simülasyonu (Hotel Simulation)** üzerinden uygulamak amacıyla geliştirilmiştir.

## İşlenen Konular ve Senaryolar

| Kavram | Uygulama ve Senaryo Detayı |
| :--- | :--- |
| **Encapsulation (Kapsülleme)** | Veri gizleme ve kontrollü erişim yönetimi (Banka hesabı bakiye/işlem senaryosu). |
| **Inheritance (Kalıtım)** | Ortak özellik ve davranışların temel sınıflardan devralınması (`Vehicle` ve araç sürüş örnekleri). |
| **`protected` Erişim Belirleyicisi** | Miras alan alt sınıflara özel üye erişimi (Otel personel hiyerarşisi). |
| **Polymorphism (`virtual` & `override`)** | Temel sınıf metotlarının alt sınıflarda ezilerek farklı davranışlar sergilemesi (`Security` ve personel sınıfları). |
| **Abstraction (Soyutlama)** | Soyut (`abstract`) sınıflar ve üyelerle şablon mimari kurgulanması (`Room` / oda yönetimi senaryosu). |

## Öne Çıkan Simülasyon Modülleri

* **Otel Personel & Güvenlik Yönetimi:** Kalıtım, `protected` üyeler ve `virtual`/`override` polimorfizmi ile farklı personel rollerinin modellenmesi.
* **Oda Soyutlaması (`Room`):** Farklı oda tiplerinin soyut temel sınıf üzerinden standartlaştırılması.
* **Temel OOP Pratikleri:** Kapsülleme (Banka senaryosu) ve araç kalıtım hiyerarşisi.

## Çalıştırma

Projeyi yerel ortamınızda çalıştırmak için **.NET SDK** kurulu olmalıdır:

```bash
dotnet restore
dotnet build
dotnet run