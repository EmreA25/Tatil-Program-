# 🇹🇷 PublicHolidayTracker

Bu proje, **Türkiye'deki resmi tatilleri** API üzerinden alarak kullanıcıya farklı sorgulama seçenekleri sunan bir **C# konsol uygulamasıdır**.  
Proje .NET SDK kullanılarak geliştirilmiştir.

---

## 🎯 Proje Amacı
Uygulama, [Nager.Date](https://date.nager.at) API’sinden 2023, 2024 ve 2025 yıllarına ait resmi tatil verilerini alır.  
Alınan JSON verileri **C# sınıfına (Holiday)** dönüştürülür ve kullanıcı aşağıdaki işlemleri konsol üzerinden yapabilir:

---

## 🧩 Özellikler
1. **Tatil listesini göster (yıl seçmeli)**  
   → Kullanıcı seçtiği yılın tüm resmi tatillerini listeler.  

2. **Tarihe göre tatil ara (gg-aa formatı)**  
   → Girilen tarihe ait tatil varsa tüm yıllar içinde gösterir.  

3. **İsme göre tatil ara**  
   → Tatil adında (Türkçe veya İngilizce) arama yapar.  

4. **Tüm tatilleri 3 yıl boyunca göster (2023–2025)**  
   → 3 yılın tüm tatillerini tek listede sunar.  

5. **Çıkış**  
   → Program sonlanır.

---

## 🏗️ Proje Yapısı

PublicHolidayTracker/
│
├── Program.cs
├── Holiday.cs
├── PublicHolidayTracker.csproj
├── bin/
└── obj/


---

## ⚙️ Gereksinimler
- [.NET 6.0 veya üstü SDK](https://dotnet.microsoft.com/en-us/download)
- Visual Studio Code veya Visual Studio

---

## 🚀 Kurulum ve Çalıştırma

### 1️⃣ Proje klasörüne git:
```bash
cd "C:\Users\emre-\Desktop\GÖRSEL PROGRAMLAMA"
