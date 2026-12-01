# 🔍 ДЕТАЛЬНЕ ПОРІВНЯННЯ: Lab3 vs Lab4
## Структура та вміст головних файлів

---

## 📊 Таблиця розрізнень

### Проєктна структура

#### **Lab3 (Попередня гілка)**
```
Zoo/
├── Zoo.Common/
│   ├── Interfaces/
│   │   ├── ICrudService.cs
│   │   ├── ICrudServiceAsync.cs
│   │   ├── IEntity.cs
│   │   └── IRepository.cs
│   ├── Models/
│   │   ├── Animal.cs
│   │   ├── Bird.cs
│   │   ├── Mammal.cs
│   │   └── Enclosure.cs
│   ├── Services/
│   │   └── CrudServiceAsync.cs
│   └── Zoo.Common.csproj
│
├── Zoo.Infrastructure/
│   ├── Models/
│   │   ├── AnimalModel.cs
│   │   ├── BirdModel.cs
│   │   ├── MammalModel.cs
│   │   ├── EnclosureModel.cs
│   │   ├── AnimalDetailModel.cs
│   │   └── KeeperModel.cs
│   ├── Repositories/
│   │   ├── GenericRepository.cs
│   │   └── MammalRepository.cs
│   ├── ZooContext.cs
│   └── Zoo.Infrastructure.csproj
│
└── Zoo.Console/
	└── Program.cs (Console додаток)
```

#### **Lab4 (Нова гілка)**
```
Zoo/
├── Zoo.Common/
│   └── (БЕЗ ЗМІН від Lab3)
│
├── Zoo.Infrastructure/
│   ├── Data/
│   │   ├── ZooContext.cs        ← НОВА (розширено)
│   │   └── ZooContextFactory.cs ← НОВИЙ
│   ├── Models/
│   │   ├── (усі від Lab3)
│   │   ├── AnimalCaregiverModel.cs ← НОВИЙ
│   │   └── CaregiverModel.cs    ← НОВИЙ
│   ├── Repositories/
│   │   ├── IRepository.cs       ← НОВИЙ
│   │   └── Repository.cs        ← НОВИЙ
│   ├── Services/
│   │   └── CrudServiceDatabaseAsync.cs ← НОВИЙ
│   ├── Helpers/
│   │   └── DatabaseHelper.cs    ← НОВИЙ
│   └── Zoo.Infrastructure.csproj (оновлено)
│
├── Zoo.Console/
│   └── (БЕЗ ЗМІН)
│
├── Zoo.REST/                    ← НОВИЙ ПРОЄКТ
│   ├── Controllers/
│   │   ├── AnimalsController.cs      ← НОВИЙ
│   │   └── EnclosuresController.cs   ← НОВИЙ
│   ├── Models/
│   │   ├── AnimalApiModel.cs         ← НОВИЙ
│   │   ├── AnimalDetailApiModel.cs   ← НОВИЙ
│   │   ├── EnclosureApiModel.cs      ← НОВИЙ
│   │   └── EnclosureDetailApiModel.cs ← НОВИЙ
│   ├── Properties/
│   │   └── launchSettings.json       ← НОВИЙ
│   ├── Program.cs                    ← НОВИЙ (DI контейнер)
│   ├── appsettings.json              ← НОВИЙ
│   ├── appsettings.Development.json  ← НОВИЙ
│   ├── Zoo.REST.csproj               ← НОВИЙ
│   └── Zoo.REST.http                 ← НОВИЙ
│
└── Zoo.slnx (оновлено - додано Zoo.REST)
```

---

## 🔄 ПОРІВНЯННЯ КЛЮЧОВИХ ФАЙЛІВ

### 1⃣ **Program.cs (Конфігурація)**

#### Lab3: Zoo.Console/Program.cs
```csharp
// Простий Console додаток
var context = new ZooContext();
var repository = new GenericRepository<AnimalModel>(context);
var service = new CrudServiceAsync<AnimalModel>(repository);

// Хардкод операцій
var animal = new AnimalModel { ... };
await service.CreateAsync(animal);
```
**Структура:** Manual dependency management

---

#### Lab4: Zoo.REST/Program.cs
```csharp
// ASP.NET Core конфігурація з Dependency Injection
var builder = WebApplication.CreateBuilder(args);

// 1. Реєстрація DbContext
builder.Services.AddDbContext<ZooContext>(options =>
	options.UseNpgsql(connectionString));

// 2. Реєстрація Generic Repository
builder.Services.AddScoped(typeof(IRepository<>), 
	typeof(GenericRepository<>));

// 3. Реєстрація CRUD Services
builder.Services.AddScoped<ICrudServiceAsync<AnimalModel>>(sp =>
	new CrudServiceAsync<AnimalModel>(
		sp.GetRequiredService<IRepository<AnimalModel>>()));

// 4. Реєстрація Swagger для документації
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
```
**Структура:** Declarative DI container + ASP.NET Core middleware

---

### 2⃣ **Контролери (новий у Lab4)**

#### Lab3: БЕЗ (Console app)

---

#### Lab4: Zoo.REST/Controllers/AnimalsController.cs
```csharp
[ApiController]
[Route("api/[controller]")]
public class AnimalsController : ControllerBase
{
	private readonly ICrudServiceAsync<AnimalModel> _animalService;

	public AnimalsController(ICrudServiceAsync<AnimalModel> animalService)
	{
		_animalService = animalService;  // DI Injection
	}

	// ====== 5 REST ENDPOINTS ======

	[HttpGet]                                    // GET /api/animals
	public async Task<ActionResult<...>> GetAllAnimals(int page = 1)
	{
		var animals = await _animalService.ReadAllAsync(page, 10);
		return Ok(animals);  // 200 OK
	}

	[HttpGet("{id}")]                            // GET /api/animals/{id}
	public async Task<ActionResult<...>> GetAnimalById(Guid id)
	{
		var animal = await _animalService.ReadAsync(id);
		if (animal == null)
			return NotFound(...);  // 404 Not Found
		return Ok(animal);  // 200 OK
	}

	[HttpPost]                                   // POST /api/animals
	public async Task<ActionResult<...>> CreateAnimal(AnimalApiModel model)
	{
		var animal = new AnimalModel { ... };
		await _animalService.CreateAsync(animal);
		return CreatedAtAction(nameof(GetAnimalById), 
			new { id = animal.Id }, animal);  // 201 Created
	}

	[HttpPut("{id}")]                            // PUT /api/animals/{id}
	public async Task<IActionResult> UpdateAnimal(Guid id, AnimalApiModel model)
	{
		var animal = await _animalService.ReadAsync(id);
		if (animal == null)
			return NotFound(...);  // 404 Not Found

		animal.Name = model.Name;
		await _animalService.UpdateAsync(animal);
		return NoContent();  // 204 No Content
	}

	[HttpDelete("{id}")]                         // DELETE /api/animals/{id}
	public async Task<IActionResult> DeleteAnimal(Guid id)
	{
		var animal = await _animalService.ReadAsync(id);
		if (animal == null)
			return NotFound(...);  // 404 Not Found

		await _animalService.RemoveAsync(animal);
		return NoContent();  // 204 No Content
	}
}
```
**Що нові:**
- 5 REST endpoints
- Правильні HTTP методи (GET, POST, PUT, DELETE)
- Правильні HTTP коди (200, 201, 204, 404)
- DI через конструктор
- Асинхронна обробка

---

### 3⃣ **Моделі для API (новий у Lab4)**

#### Lab3: БЕЗ моделей для API

---

#### Lab4: Zoo.REST/Models/

```csharp
// === AnimalApiModel.cs ===
// Використовується для POST/PUT запитів
public class AnimalApiModel
{
	public string? Name { get; set; }
	public string? Species { get; set; }
	public int Age { get; set; }
	public Guid? EnclosureId { get; set; }
}

// === AnimalDetailApiModel.cs ===
// Використовується для GET відповідей
public class AnimalDetailApiModel
{
	public Guid Id { get; set; }              // ID для ідентифікації
	public string? Name { get; set; }
	public string? Species { get; set; }
	public int Age { get; set; }
	public Guid? EnclosureId { get; set; }
	public string? EnclosureName { get; set; } // Доп. інформація
}

// === EnclosureApiModel.cs ===
public class EnclosureApiModel
{
	public string? Name { get; set; }
	public double Area { get; set; }
	public int Capacity { get; set; }
}

// === EnclosureDetailApiModel.cs ===
public class EnclosureDetailApiModel
{
	public Guid Id { get; set; }
	public string? Name { get; set; }
	public double Area { get; set; }
	public int Capacity { get; set; }
	public int AnimalCount { get; set; }
	public List<string> AnimalNames { get; set; }
}
```

**Чому раніше не було:**
- L3: Console app - не потребувала API
- L4: REST API потребує контрактів для клієнта

**Переваги DTO:**
- Разділення API контракту від DB моделі
- Контроль над тим, що бачить клієнт
- Можна мати различни моделі для Create, Read, Update

---

### 4⃣ **ZooContext.cs (розширено)**

#### Lab3: ZooContext.cs (базова версія)
```csharp
public class ZooContext : DbContext
{
	public DbSet<AnimalModel> Animals { get; set; }
	public DbSet<EnclosureModel> Enclosures { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		// Хардкод connection string
		string connectionString = "Host=localhost;...";
		optionsBuilder.UseNpgsql(connectionString);
	}
}
```

#### Lab4: Zoo.Infrastructure/Data/ZooContext.cs (розширено)
```csharp
public class ZooContext : DbContext
{
	// Вся функціональність Lab3 +

	public ZooContext() { }
	public ZooContext(DbContextOptions<ZooContext> options) : base(options) { }
	// ↑ Дозволяє передати options через DI

	public DbSet<AnimalModel> Animals { get; set; } = null!;
	public DbSet<KeeperModel> Keepers { get; set; } = null!;      // НОВИЙ
	public DbSet<AnimalCaregiverModel> AnimalCaregivers { get; set; } = null!; // НОВИЙ

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// Розширена конфігурація...
		// TPT спадщина, Foreign Keys, Cascade Delete
	}

	// БЕЗ OnConfiguring - connection string передається через DI
}

// === НОВИЙ: ZooContextFactory.cs ===
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ZooContext>
{
	public ZooContext CreateDbContext(string[] args)
	{
		var connectionString = "Host=localhost;...";
		var optionsBuilder = new DbContextOptionsBuilder<ZooContext>();
		optionsBuilder.UseNpgsql(connectionString);
		return new ZooContext(optionsBuilder.Options);
	}
}
// ↑ Для міграцій EF Core
```

**Зміни:**
- Додано конструктор з параметром для DI
- Додано нові DbSets
- Видалено OnConfiguring (connection string тепер з appsettings)
- Додано DesignTimeDbContextFactory для міграцій

---

### 5⃣ **appsettings.json (новий у Lab4)**

#### Lab3: БЕЗ (Console app не потребував)

---

#### Lab4: Zoo.REST/appsettings.json
```json
{
  "Logging": {
	"LogLevel": {
	  "Default": "Information",
	  "Microsoft.AspNetCore": "Warning"
	}
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
	"DefaultConnection": "Host=localhost;Port=5432;Database=ZooDb;Username=postgres;Password=REDACTED"
  }
}
```

**Призначення:**
- Конфігурація логування
- Connection string для БД (замість хардкода)
- Дозволяє менювати параметри без перекомпіляції

---

## 📈 ПОРІВНЯННЯ ФУНКЦІОНАЛЬНОСТІ

### Endpoints

| Операція | Lab3 | Lab4 | Приклад Lab4 |
|----------|------|------|-------------|
| Create Animal | Код | ✅ API | `POST /api/animals` |
| Read Animal | Код | ✅ API | `GET /api/animals/{id}` |
| Read All Animals | Код | ✅ API + Pagination | `GET /api/animals?page=1&amount=10` |
| Update Animal | Код | ✅ API | `PUT /api/animals/{id}` |
| Delete Animal | Код | ✅ API | `DELETE /api/animals/{id}` |

### HTTP Status Codes

| Результат | Lab3 | Lab4 |
|-----------|------|------|
| Успіх (Get) | N/A | `200 OK` |
| Успіх (Create) | N/A | `201 Created` |
| Успіх (Update/Delete) | N/A | `204 No Content` |
| Помилка (Невірні дані) | N/A | `400 Bad Request` |
| Помилка (Не знайдена) | N/A | `404 Not Found` |

### Архітектура

| Аспект | Lab3 | Lab4 |
|--------|------|------|
| Шари архітектури | 2 | **3** (Presentation + Business + Data) |
| Dependency Injection | Manual | **ASP.NET Core DI Container** |
| HTTP API | Наявність | **REST з 10 endpoints** |
| DTO моделі | Наявність | **4 моделі для API** |
| Документація | Наявність | **Swagger UI** |
| Пагінація | Code-only | **API endpoint parameter** |
| Логування | Console | **ASP.NET Core ILogger** |

---

## 🎯 КЛЮЧОВІ РІЗНИЦІ

### 1️⃣ Архітектурна парадигма
- **Lab3:** Console додаток з прямими викликами сервісів
- **Lab4:** REST API з Dependency Injection контейнером

### 2️⃣ Комунікація з даними
- **Lab3:** С# код (Program.cs)
- **Lab4:** HTTP запроси (GET, POST, PUT, DELETE)

### 3️⃣ Конфігурація
- **Lab3:** Хардкод в коді
- **Lab4:** appsettings.json (runtime конфігурація)

### 4️⃣ Масштабованість
- **Lab3:** Лінійна (код = операція)
- **Lab4:** Експоненціальна (контролери можуть обслуговувати тисячі запитів)

### 5️⃣ Тестованість
- **Lab3:** Важко мокувати
- **Lab4:** Легко мокувати через DI

---

## 📝 РЕЗЮМЕ

**Lab3 (Основа):**
```
Console App
  └─ Service (CRUD)
	  └─ Repository
		  └─ DbContext
			  └─ Database
```

**Lab4 (Розширення):**
```
REST API (Program.cs з DI)
  ├─ Controllers (10 endpoints)
  │   ├─ DTO Models (запит/відповідь)
  │   └─ Inject: ICrudServiceAsync<T>
  │
  ├─ Services (Бізнес-логіка)
  │   └─ Inject: IRepository<T>
  │
  └─ Repositories + DbContext
	  └─ Database
```

**Основна нововведення:** Від ручного управління залежностями до автоматичного DI контейнера в контексті REST API.
