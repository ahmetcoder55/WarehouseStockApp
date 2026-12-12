# WarehouseStockApp

N-Katmanlı Mimari (N-Tier Architecture) prensiplerine uygun olarak geliştirilmiş, .NET 10 ve Entity Framework Core (SQLite) tabanlı konsol depo ve stok yönetim uygulaması.

## Mimari ve Kullanılan Tasarım Desenleri

Proje 4 ana katmandan oluşur:

* **WarehouseStockApp.Entities:** Veritabanı varlıkları (`Product`, `StockMovement`), enum yapıları (`MovementType`) ve operasyon sonuçlarını taşıyan **Result Pattern** (`IResult`, `IDataResult<T>`, `Result`, `DataResult<T>`) sınıfları.
* **WarehouseStockApp.DataAccess:** EF Core `WarehouseDbContext`, **Generic Repository Pattern** (`IGenericRepository<T>`, `EfGenericRepositoryBase<TEntity, TContext>`), entity bazlı repository arayüzleri (`IProductDal`, `IStockMovementDal`), **Unit of Work Pattern** (`IUnitOfWork`, `EfUnitOfWork`), EF Core Migrations ve `DbSeeder`.
* **WarehouseStockApp.Business:** İş kuralları, validasyonlar, DTO sınıfları (`CreateProductDto`, `UpdateProductDto`, `ProductDto`, `CreateStockMovementDto`, `StockMovementDto`), manuel mapping ve servis katmanı (`IProductService`, `ProductManager`, `IStockMovementService`, `StockMovementManager`, `IBusinessUnitOfWork`, `BusinessUnitOfWork`).
* **WarehouseStockApp.ConsoleUI:** Kullanıcı etkileşimli konsol arayüzü, tablo raporlama, arama/filtreleme, sayım farkı düzeltme, toplu stok girişi ve CSV dışa aktarma araçları.

## Proje Yapısı

WarehouseStockApp/
├── WarehouseStockApp.sln
├── README.md
├── .gitattributes
├── WarehouseStockApp.Entities/
│   ├── Models/
│   └── Results/
├── WarehouseStockApp.DataAccess/
│   ├── Abstract/
│   ├── Concrete/
│   └── Data/
├── WarehouseStockApp.Business/
│   ├── Abstract/
│   ├── Concrete/
│   └── DTOs/
└── WarehouseStockApp.ConsoleUI/
    └── Program.cs

## Özellikler

* Ürün ekleme, güncelleme, silme ve ID/SKU ile sorgulama
* Benzersiz SKU kontrolü ve kritik stok seviyesi takibi
* Tekli ve toplu stok girişi (`StockIn`), yetersiz stok korumalı stok çıkışı (`StockOut`)
* Fiziksel sayım farkı düzeltmesi ve ürün bazlı hareket geçmişi görüntüleme
* Depo genel durum özeti (Dashboard)
* Başlangıç örnek verisi (`DbSeeder`) ve CSV formatında rapor dışa aktarma


## Kurulum ve Çalıştırma 

1. Depoyu klonlayın ve proje dizinine girin:
   ```bash
   git clone https://github.com/ahmetcoder55/WarehouseStockApp.git
   cd WarehouseStockApp

2. Çalıştırma
 ```bash
 dotnet restore
 dotnet build