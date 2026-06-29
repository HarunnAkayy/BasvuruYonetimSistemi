# Başvuru Yönetim Sistemi

Aile ve Sosyal Hizmetler İl Müdürlükleri için sosyal destek başvuru yönetim sistemi.

## Mimari

```
BasvuruYonetimSistemi/
├── BasvuruYonetimSistemi.sln
├── src/
│   ├── BasvuruYonetimSistemi.Api/
│   ├── BasvuruYonetimSistemi.Application/
│   ├── BasvuruYonetimSistemi.Domain/
│   └── BasvuruYonetimSistemi.Infrastructure/
└── client/basvuru-client/
```

## Kurulum

### Backend

```bash
cd C:\Users\Harun\source\repos\BasvuruYonetimSistemi
dotnet restore
dotnet build
dotnet run --project src/BasvuruYonetimSistemi.Api
```

### Frontend

```bash
cd client/basvuru-client
npm install
npm run dev
```

## Seed Kullanıcılar

| Kullanıcı | Şifre | Rol |
|-----------|-------|-----|
| admin | Admin123! | Admin |
| uzman1 | Uzman123! | Personnel |
| vatandas1 | Vatandas123! | Citizen |
