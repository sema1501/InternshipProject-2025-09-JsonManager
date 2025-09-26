# 🎵 Internship Project 2025 - JsonManager

Bu proje, **ASP.NET Core MVC** ile geliştirilmiş,  
**YouTube oynatma listeleri** ve **canlı yayın (current & planned)** verilerini yönetip **FTP üzerinden JSON** formatında paylaşmayı sağlayan bir uygulamadır.  

---

## ✨ Yeni Özellikler (v1.0)

### 📂 Playlist Yönetimi
- Playlist ekleme, güncelleme, silme  
- TR & EN dil desteği (PlaylistNameTr / PlaylistNameEn)  

### 📺 Canlı Yayın Yönetimi
- **Current Live Stream**: Anlık canlı yayın ekleme/düzenleme  
- **Planned Live Stream**: Planlı yayınlar için tarih/saat planlama  

### 🌐 FTP JSON Servisi
- JSON dosyalarını otomatik olarak FTP’ye yükleme  
- Güvenli bağlantı (TLS) desteği  

---

## 🚀 Nasıl Çalıştırılır?

### 1️⃣ Projeyi klonla
```bash
git clone https://github.com/MatriksIQ-Intern/InternshipProject-2025-09-JsonManager.git
cd InternshipProject-2025-09-JsonManager
```

### 2️⃣ Bağımlılıkları yükle
```bash
dotnet restore
```

### 3️⃣ Projeyi çalıştır
```bash
dotnet run
```
👉 Uygulama varsayılan olarak şu adreste çalışır: http://localhost:5007

---

## ⚙️ Kullanılan Teknolojiler
🟣 ASP.NET Core 9

🟢 Entity Framework Core

🔵 FluentFTP

🎨 Bootstrap 5

## 👨‍💻 Geliştirici Notları
- `bin/` ve `obj/` klasörleri `.gitignore` ile hariç tutulmuştur  
- `appsettings.json` dosyasında FTP ayarları yapılandırılmalıdır  
