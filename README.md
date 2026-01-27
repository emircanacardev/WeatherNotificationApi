<div align="center">
  <h3>
    <a href="#-english">English</a> | <a href="#-türkçe">Türkçe</a>
  </h3>
</div>

---

<h1 id="-english">Weather Notification API - English</h1>

![.NET Core](https://img.shields.io/badge/.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Microservices](https://img.shields.io/badge/Architecture-Microservices-blue)

**Weather Notification API** is a robust ASP.NET Core Web API project designed to send personalized weather alerts based on user preferences. The system orchestrates a scheduled background task that fetches real-time weather data, filters it against user-defined criteria (rain, temperature thresholds), and dispatches dynamic HTML emails via a dedicated mail microservice.

![HTML Mail](mail_html.png)

## Key Features

* **User Authentication:** Secure Register/Login system.
* **Granular Notification Preferences:**
    * Daily scheduled reports.
    * Condition-based alerts (e.g., "Notify if raining").
    * Threshold-based alerts (e.g., "Notify if temp > 25°C").
    * City-specific configurations.
* **Background Scheduler:** A timer-based system that checks for trigger conditions every minute.
* **Dynamic HTML Email Builder:** Generates rich HTML email content programmatically (`BuildMail`).
* **Microservice Integration:** Decoupled email delivery via `SendMailApiClient` communicating with a separate Mail Microservice.
* **External API Integration:** Consumes third-party weather data providers.
* **Clean Architecture:** Implements DTO Pattern, Dependency Injection, and comprehensive Logging mechanisms.

## System Architecture

The project follows a layered architecture to ensure separation of concerns:

```mermaid
graph TD;
    Controller --> ServiceLayer;
    ServiceLayer --> DbContext;
    NotificationScheduler --> NotificationProcessingService;
    NotificationProcessingService --> WeatherApiClient;
    NotificationProcessingService --> BuildMail;
    BuildMail --> SendMailApiClient;
    SendMailApiClient --> MailMicroservice;
```

## Notification Workflow

1.  **Scheduler Trigger:** The background scheduler activates every minute.
2.  **User Matching:** Identifies users whose notification schedules match the current time.
3.  **Data Fetching:** Retrieves real-time data from the External Weather API.
4.  **Decision Engine:** Compares weather data against user constraints (Temperature/Rain).
5.  **Content Generation:** If conditions are met, `BuildMail` generates a dynamic HTML email.
6.  **Dispatch:** The email is sent to the Mail Microservice via `SendMailApiClient`.

## Tech Stack

* **Framework:** ASP.NET Core Web API
* **Database:** SQL Server (Entity Framework Core)
* **Communication:** HttpClient (for External API & Microservice calls)
* **Serialization:** System.Text.Json
* **Testing:** Postman (End-to-end endpoint testing)

---

<h1 id="-türkçe">Weather Notification API - Türkçe</h1>

![.NET Core](https://img.shields.io/badge/.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Microservices](https://img.shields.io/badge/Architecture-Microservices-blue)

**Weather Notification API**, kullanıcı tercihlerine göre kişiselleştirilmiş hava durumu bildirimleri yöneten bir ASP.NET Core Web API projesidir. Sistem, belirlenen zamanlarda dış API'den veri çeker, kullanıcı kriterlerine (yağmur, sıcaklık eşiği vb.) göre filtreler ve sonuçları dinamik HTML e-posta olarak iletir.

![HTML Mail](mail_html.png)

## Öne Çıkan Özellikler

* **User Authentication:** Kayıt ve giriş işlemleri.
* **Gelişmiş Bildirim Tercihleri:**
    * Günlük periyodik bildirimler.
    * Duruma dayalı bildirimler (Örn: Yağmur durumu).
    * Eşik tabanlı bildirimler (Örn: Belirli bir sıcaklığın altı/üstü).
    * Şehir bazlı özelleştirme.
* **Scheduler System:** Dakikalık periyotlarla çalışan arka plan kontrol mekanizması.
* **HTML Mail Builder:** `BuildMail` yapısı ile kod içinden dinamik HTML şablon üretimi.
* **Microservice Communication:** Mail gönderimi, `SendMailApiClient` aracılığıyla ayrı bir Mail Mikroservisine delege edilmiştir.
* **Clean Code:** DTO Pattern, Dependency Injection ve Loglama altyapısı.

## Mimari Genel Bakış

Proje, veri akışını ve bağımlılıkları yönetmek için katmanlı bir yapı kullanır:

* **Controller -> Service -> DbContext:** Standart veri erişim akışı.
* **NotificationScheduler:** Tetikleyici mekanizma.
* **NotificationProcessingService:** Karar motoru (Decision Engine).
* **WeatherApiClient:** Dış servis entegrasyonu.
* **SendMailApiClient:** Mail mikroservisi ile haberleşen istemci.

## Bildirim Akışı (Workflow)

1.  **Scheduler:** Sistem her dakika tetiklenir.
2.  **Matching:** Bildirim zamanı gelen kullanıcılar filtrelenir.
3.  **Data Fetching:** İlgili lokasyonlar için Hava Durumu API'sinden güncel veri çekilir.
4.  **Processing:** Kullanıcının belirlediği kriterler (Sıcaklık/Yağmur) kontrol edilir.
5.  **Build:** Şartlar sağlanıyorsa HTML formatında mail içeriği oluşturulur.
6.  **Delivery:** Oluşturulan içerik Mail Mikroservisine post edilir.

## Teknoloji Yığını (Tech Stack)

* **Framework:** ASP.NET Core Web API
* **Database:** SQL Server (Entity Framework Core)
* **Network:** HttpClient (Dış API ve Mikroservis iletişimi için)
* **Testing:** Postman (Tüm senaryolar test edilmiştir)

---
*Developer: [Emircan Açar](https://github.com/emircanacardev)*
