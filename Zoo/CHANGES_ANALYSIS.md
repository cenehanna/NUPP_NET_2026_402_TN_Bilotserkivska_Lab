# Аналіз змін між гілками Lab3 та Lab4
## Порівняльний звіт основних файлів

---

## 📊 Зведення змін

### Статистика
- **Нових файлів:** 27 (в основному в папці Zoo.REST)
- **Модифікованих файлів:** 1 (Zoo.slnx - додано новий проєкт)
- **Видалених файлів:** 0

### Структура змін по категоріям

| Категорія | Кількість | Примітка |
|-----------|-----------|---------|
| **Zoo.REST проєкт** | 13 файлів | Новий REST API проєкт |
| **Zoo.Infrastructure** | 8 файлів | Нові моделі та сервіси |
| **CryptoRGR проєкт** | 6 файлів | Окремий проєкт (не пов'язаний) |
| **Документація** | 1 файл | Lab4_Report.md |
| **Solution** | 1 файл | Zoo.slnx (оновлено) |

---

## 🚀 ОСНОВНІ ФАЙЛИ ЗМІН у порядку важливості

### **1️⃣ НАЙГОЛОВНІШИЙ: Zoo.REST/Program.cs**
**Статус:** ✨ Новий  
**Важливість:** 🔴 КРИТИЧНА

```
Zoo/Zoo.REST/Program.cs
├─ Конфігурація Dependency Injection (DI)
├─ Реєстрація DbContext (ZooContext)
├─ Реєстрація Repository<T> (IRepository<T>)
├─ Реєстрація CRUD Services
├─ Swagger/Swashbuckle конфігурація
├─ Логування
└─ Middleware конфігурація
```

**Що змінилося:** Впровадження повної DI архітектури для боротьби з залежностями у REST API.

---

### **2️⃣ НАЙГОЛОВНІШИЙ: Zoo.REST/Controllers/**
**Статус:** ✨ Новий  
**Важливість:** 🔴 КРИТИЧНА

#### `Zoo/Zoo.REST/Controllers/AnimalsController.cs`
- **5 REST endpoints:**
  - `GET /api/animals` - отримати з пагінацією
  - `GET /api/animals/{id}` - отримати одну
  - `POST /api/animals` - створити
  - `PUT /api/animals/{id}` - оновити
  - `DELETE /api/animals/{id}` - видалити
- **Впровадження:** ICrudServiceAsync<AnimalModel>

#### `Zoo/Zoo.REST/Controllers/EnclosuresController.cs`
- **5 REST endpoints:** (аналогічна структура)
  - `GET /api/enclosures` - отримати з пагінацією
  - `GET /api/enclosures/{id}` - отримати одну
  - `POST /api/enclosures` - створити
  - `PUT /api/enclosures/{id}` - оновити
  - `DELETE /api/enclosures/{id}` - видалити
- **Впровадження:** ICrudServiceAsync<EnclosureModel>

**Що змінилося:** Додано 10 REST endpoints для управління тваринами та вольєрами з правильними HTTP методами та статус кодами (200, 201, 204, 400, 404).

---

### **3️⃣ НАЙГОЛОВНІШИЙ: Zoo.REST/Models/**
**Статус:** ✨ Новий  
**Важливість:** 🔴 КРИТИЧНА

#### Нові DTO моделі для API (4 файли):

| Файл | Призначення | Властивості |
|------|-----------|-----------|
| **AnimalApiModel.cs** | DTO для запиту (Create/Update) | Name, Species, Age, EnclosureId |
| **AnimalDetailApiModel.cs** | DTO для відповіді (Read) | Id, Name, Species, Age, EnclosureId, EnclosureName |
| **EnclosureApiModel.cs** | DTO для запиту (Create/Update) | Name, Area, Capacity |
| **EnclosureDetailApiModel.cs** | DTO для відповіді (Read) | Id, Name, Area, Capacity, AnimalCount, AnimalNames |

**Що змінилося:** Впровадження 3-рівневої архітектури через розділення DTO моделей для API від DB сутностей (із Zoo.Infrastructure).

---

### **4️⃣ КРИТИЧНИЙ: Zoo.REST/appsettings.json**
**Статус:** ✨ Новий  
**Важливість:** 🔴 КРИТИЧНА

```json
{
  "Logging": { "LogLevel": { "Default": "Information" } },
  "AllowedHosts": "*",
  "ConnectionStrings": {
	"DefaultConnection": "Host=localhost;Port=5432;Database=ZooDb;User=postgres;Password=REDACTED"
  }
}
```

**Що змінилося:** Додано конфігурація для підключення до PostgreSQL БД.

---

### **5️⃣ ІСТОТНИЙ: Zoo/Zoo.slnx (Solution File)**
**Статус:** ✏️ Модифікований  
**Важливість:** 🟡 ВАЖЛИВА

**Що змінилося:** Додано новий проєкт Zoo.REST до solution.

```diff
+ Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Zoo.REST", "Zoo.REST\Zoo.REST.csproj", ...
```

---

### **6️⃣ ВАЖЛИВА: Zoo.REST/Zoo.REST.csproj**
**Статус:** ✨ Новий  
**Важливість:** 🟡 ВАЖЛИВА

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
	<TargetFramework>net8.0</TargetFramework>
	...
  </PropertyGroup>
  <ItemGroup>
	<PackageReference Include="Swashbuckle.AspNetCore" Version="6.4.0" />
	<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.11" />
  </ItemGroup>
  <ItemGroup>
	<ProjectReference Include="..\Zoo.Common\Zoo.Common.csproj" />
	<ProjectReference Include="..\Zoo.Infrastructure\Zoo.Infrastructure.csproj" />
  </ItemGroup>
</Project>
```

**Що змінилося:**
- Додано Swashbuckle для Swagger
- Додано EF Core
- Лінковано Zoo.Common та Zoo.Infrastructure проєкти

---

### **7️⃣ ДОДАТКОВІ: Zoo.Infrastructure/ (8 нових файлів)**
**Статус:** ✨ Нові  
**Важливість:** 🟠 ВАЖЛИВА

#### Дані файли були створені в Lab4, але відсутні в Lab3:

1. **Zoo.Infrastructure/Data/ZooContext.cs**
   - DbContext для PostgreSQL
   - DbSets для Animal, Mammal, Bird, Enclosure, AnimalDetail, Keeper
   - OnModelCreating конфігурація (TPT, FK, Cascade)

2. **Zoo.Infrastructure/Data/ZooContextFactory.cs**
   - DesignTimeDbContextFactory для міграцій

3. **Zoo.Infrastructure/Models/ (3 нові моделі)**
   - `AnimalCaregiverModel.cs` - зв'язок M2M
   - `CaregiverModel.cs` - опікун тварин
   - (+ інші моделі що розширюють функціональність)

4. **Zoo.Infrastructure/Repositories/**
   - `IRepository.cs` - інтерфейс репозиторію
   - `Repository.cs` - базова реалізація

5. **Zoo.Infrastructure/Services/**
   - `CrudServiceDatabaseAsync.cs` - специфічна реалізація сервісу

6. **Zoo.Infrastructure/Helpers/**
   - `DatabaseHelper.cs` - допоміжні функції БД

---

## 📈 ЗМІНИ ПО ШАРАМ АРХІТЕКТУРи

### **Presentation Layer (Нов)**
```
Zoo.REST/
├─ Program.cs                      ← DI конфігурація
├─ Controllers/
│  ├─ AnimalsController.cs         ← 5 endpoints для тварин
│  └─ EnclosuresController.cs      ← 5 endpoints для вольєрів
└─ Models/
   ├─ AnimalApiModel.cs            ← DTO для запиту
   ├─ AnimalDetailApiModel.cs      ← DTO для відповіді
   ├─ EnclosureApiModel.cs         ← DTO для запиту
   └─ EnclosureDetailApiModel.cs   ← DTO для відповіді
```

### **Business Logic Layer (Використовується)**
```
Zoo.Common/
└─ Services/
   └─ CrudServiceAsync<T>          ← Нові асинхронні методи
```

### **Data Access Layer (Розширено)**
```
Zoo.Infrastructure/
├─ Data/
│  └─ ZooContext.cs                ← Новий DbContext
├─ Models/
│  └─ (+ 3 нові моделі)
└─ Repositories/
   └─ GenericRepository<T>         ← Використовується в DI
```

---

## 🔄 ПОРІВНЯННЯ: Lab3 vs Lab4

### Lab3 (Попередня)
- ✅ Console додаток
- ✅ Базові моделі (Animal, Enclosure)
- ✅ Синхронний CRUD сервіс
- ✅ EF Core конфігурація (базова)

### Lab4 (Нова)
- ✅ **+ REST API (ASP.NET Core)**
- ✅ **+ DTO моделі для API**
- ✅ **+ Асинхронна обробка (async/await)**
- ✅ **+ Dependency Injection контейнер**
- ✅ **+ 10 REST endpoints (2 контролери)**
- ✅ **+ Swagger документація**
- ✅ **+ Правильні HTTP коди (200, 201, 204, 400, 404)**
- ✅ **+ Пагінація**
- ✅ **+ Логування**

---

## 🎯 ТОП-5 НАЙГОЛОВНІШИХ ФАЙЛІВ для розуміння Lab4

### 1. **Zoo.REST/Program.cs**
```csharp
// Найважливіший файл для розуміння DI та конфігурації
builder.Services.AddDbContext<ZooContext>(...);
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ICrudServiceAsync<AnimalModel>>(...);
```
**Чому:** Де реєструються усі сервіси та залежності.

---

### 2. **Zoo.REST/Controllers/AnimalsController.cs**
```csharp
// Приклад REST контролера з усіма операціями CRUD
[HttpGet]     // GET /api/animals
[HttpPost]    // POST /api/animals
[HttpPut]     // PUT /api/animals/{id}
[HttpDelete]  // DELETE /api/animals/{id}
```
**Чому:** Демонструє практичне впровадження REST API.

---

### 3. **Zoo.REST/Models/AnimalApiModel.cs & AnimalDetailApiModel.cs**
```csharp
// DTO запиту vs DTO відповіді
public class AnimalApiModel { Name, Species, Age }        // запит
public class AnimalDetailApiModel { Id, Name, ... }       // відповідь
```
**Чому:** Показує розділення контрактів для API від DB моделей.

---

### 4. **Zoo.Infrastructure/Data/ZooContext.cs**
```csharp
// Конфігурація БД та сутностей
public DbSet<AnimalModel> Animals { get; set; }
protected override void OnModelCreating(ModelBuilder modelBuilder) { ... }
```
**Чому:** Визначає схему БД та связи між сутностями.

---

### 5. **Zoo.REST/appsettings.json**
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Host=localhost;..."
  }
}
```
**Чому:** Конфігурація підключення до БД для runtime.

---

## 📝 РЕЗЮМЕ ЗМІН

| Аспект | Lab3 | Lab4 | Зміна |
|--------|------|------|-------|
| Типи проєктів | Console | Console + Web API | +1 |
| REST endpoints | 0 | 10 | +10 |
| DTO моделі | 0 | 4 | +4 |
| HTTP методи | 0 | 5 (GET, POST, PUT, DELETE) | +5 |
| DI контейнер | Ні | Так | ✅ |
| Swagger | Ні | Так | ✅ |
| Пагінація | Ні | Так | ✅ |
| Асинхронна обробка | Ні | Так | ✅ |

---

## 🔗 БЛОК-СХЕМА АРХІТЕКТУРИ Lab4

```
Client (Browser/Postman)
	↓
HTTPS Request (GET, POST, PUT, DELETE)
	↓
┌─────────────────────────────────────────────┐
│     Zoo.REST - Presentation Layer            │
│  ┌─────────────────────────────────────────┐ │
│  │  AnimalsController                      │ │
│  │  EnclosuresController                   │ │
│  │  (Models: AnimalApiModel, ...)          │ │
│  └─────────────────────────────────────────┘ │
└─────────────────────────────────────────────┘
	↓ (Inject ICrudServiceAsync<T>)
┌─────────────────────────────────────────────┐
│  Zoo.Common - Business Logic Layer           │
│  ┌─────────────────────────────────────────┐ │
│  │  CrudServiceAsync<T>                    │ │
│  │  (IRepository<T> dependency)            │ │
│  └─────────────────────────────────────────┘ │
└─────────────────────────────────────────────┘
	↓ (Inject IRepository<T>)
┌─────────────────────────────────────────────┐
│  Zoo.Infrastructure - Data Access Layer      │
│  ┌─────────────────────────────────────────┐ │
│  │  GenericRepository<T>                   │ │
│  │  ├─ ZooContext                          │ │
│  │  └─ DbSet<T>                            │ │
│  └─────────────────────────────────────────┘ │
└─────────────────────────────────────────────┘
	↓ (EF Core Queries)
┌─────────────────────────────────────────────┐
│        PostgreSQL Database                   │
│  ┌─────────────────────────────────────────┐ │
│  │  Tables: Animals, Enclosures, ...       │ │
│  └─────────────────────────────────────────┘ │
└─────────────────────────────────────────────┘
	↓ (Data + HTTP Status Code)
Response (JSON + 200/201/204/400/404)
	↓
Client (Browser/Postman)
```

---

## ✅ ВИСНОВОК

**Головні матеріали для вивчення Lab4:**

1. 📄 **Zoo.REST/Program.cs** - Як налаштувати DI
2. 🎮 **Zoo.REST/Controllers/** - Як писати REST endpoints
3. 📦 **Zoo.REST/Models/** - DTO паттерн
4. 🗄️ **Zoo.Infrastructure/Data/ZooContext.cs** - Конфігурація БД
5. ⚙️ **Zoo.REST/appsettings.json** - Конфігурація runtime

**Найбільше змін у папках:** 
- `Zoo.REST/` (13 нових файлів) - це основна нова функціональність
- `Zoo.Infrastructure/Data/` (8 нових файлів) - підтримуюча інфраструктура

Всі зміни спрямовані на впровадження **REST API з 3-рівневою архітектурою** та **Dependency Injection контейнером**.
