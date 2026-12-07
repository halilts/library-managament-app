# Library Management App

C# ve Windows Forms kullanılarak geliştirilmiş masaüstü kütüphane yönetim uygulaması. Proje, Nesne Yönelimli Programlama dersi kapsamında hazırlanmıştır.

## Özellikler

- Kullanıcı kaydı ve giriş
- Kitap ekleme, listeleme, güncelleme, silme ve arama
- Kitap türlerini yönetme ve türe göre filtreleme
- Kullanıcı kayıtlarını yönetme
- İşlem geçmişini görüntüleme
- Kitap, tür, sayfa ve kullanıcı sayılarını gösteren ana ekran
- Verileri yerel metin dosyalarında saklama

## Teknolojiler

- C#
- .NET 10
- Windows Forms

## Gereksinimler

- Windows
- .NET 10 SDK

## Çalıştırma

Proje klasöründe terminal açıp şu komutu çalıştırın:

```powershell
dotnet run --project LibraryApp.csproj
```

Derlemek için:

```powershell
dotnet build LibraryApp.csproj
```

İlk çalıştırmada uygulama, çalıştırılabilir dosyanın yanında `Data` klasörünü oluşturur ve başlangıç kitap türlerini ekler. Kullanıcı, kitap, tür ve işlem kayıtları bu klasördeki metin dosyalarında tutulur.

## Veri ve güvenlik notu

Bu proje eğitim amaçlı bir çalışmadır . Kullanıcı parolaları yerel metin dosyalarında açık biçimde saklanır; bu nedenle uygulamada gerçek parolalar veya kişisel bilgiler kullanılmamalıdır. `Data` klasörü ve içindeki çalışma kayıtları GitHub deposuna eklenmemelidir.

