using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zoo.Common.Interfaces;
using Zoo.Infrastructure.Models;
using Zoo.REST.Models;

namespace Zoo.REST.Controllers;

/// <summary>
/// REST API контролер для керування сутностями тварин у зоопарку.
/// Реалізує стандартні CRUD-операції (створення, читання, оновлення, видалення) з використанням відповідних HTTP-методів і статус-кодів.
/// </summary>
[ApiController] // Вмикає автоматичну прив'язку даних запиту та стандартну поведінку REST API
[Route("api/[controller]")] // Базовий маршрут контролера: api/Animals
[Produces("application/json")] // Вказує, що відповіді повертаються у форматі JSON
public class AnimalsController : ControllerBase
{
    private readonly ICrudServiceAsync<AnimalModel> _animalService;
    private readonly ICrudServiceAsync<EnclosureModel> _enclosureService;
    private readonly ILogger<AnimalsController> _logger;

    /// <summary>
    /// Конструктор із впровадженням залежностей (Dependency Injection) для сервісів роботи з даними та логера.
    /// </summary>
    public AnimalsController(
        ICrudServiceAsync<AnimalModel> animalService,
        ICrudServiceAsync<EnclosureModel> enclosureService,
        ILogger<AnimalsController> logger)
    {
        _animalService = animalService;
        _enclosureService = enclosureService;
        _logger = logger;
    }

    /// <summary>
    /// Отримує список тварин із підтримкою пагінації.
    /// </summary>
    /// <param name="page">Номер сторінки (за замовчуванням 1)</param>
    /// <param name="amount">Кількість записів на сторінці (за замовчуванням 10)</param>
    /// <returns>Список тварин з інформацією про їхні вольєри (200 OK)</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<AnimalDetailApiModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AnimalDetailApiModel>>> GetAllAnimals([FromQuery] int page = 1, [FromQuery] int amount = 10)
    {
        _logger.LogInformation($"Getting animals page: {page}, amount: {amount}");

        // Асинхронне завантаження сторінки тварин разом із пов'язаною сутністю вольєра (Include на рівні БД)
        var animals = await _animalService.ReadAllAsync(page, amount, a => a.Enclosure);

        // Проєкція (мапінг) моделей бази даних у вихідні API-моделі для клієнта
        var result = animals.Select(a => new AnimalDetailApiModel
        {
            Id = a.Id,
            Name = a.Name,
            Species = a.Species,
            Age = a.Age,
            EnclosureId = a.EnclosureId,
            EnclosureName = a.Enclosure?.Name // Безпечне отримання назви вольєра (null, якщо тварина без вольєра)
        }).ToList();

        return Ok(result);
    }

    /// <summary>
    /// Отримує детальну інформацію про конкретну тварину за її унікальним ідентифікатором (GUID).
    /// </summary>
    /// <param name="id">Унікальний ідентифікатор тварини</param>
    /// <returns>Дані тварини (200 OK) або повідомлення про відсутність запису (404 Not Found)</returns>
    [HttpGet("{id}")]
    [Authorize(Roles = "Visitor,Zookeeper,Admin")]
    [ProducesResponseType(typeof(AnimalDetailApiModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AnimalDetailApiModel>> GetAnimalById(Guid id)
    {
        _logger.LogInformation($"Getting animal with ID: {id}");

        // Пошук тварини за ID із підвантаженням пов'язаного вольєра
        var animal = await _animalService.ReadAsync(id, a => a.Enclosure);
        if (animal == null)
        {
            _logger.LogWarning($"Animal not found with ID: {id}");
            return NotFound(new { message = $"Animal with ID {id} not found" });
        }

        var result = new AnimalDetailApiModel
        {
            Id = animal.Id,
            Name = animal.Name,
            Species = animal.Species,
            Age = animal.Age,
            EnclosureId = animal.EnclosureId,
            EnclosureName = animal.Enclosure?.Name
        };

        return Ok(result);
    }

    /// <summary>
    /// Створює новий запис тварини в базі даних.
    /// Перевіряє коректність вхідних даних та існування вказаного вольєра.
    /// </summary>
    /// <param name="model">Вхідна модель із тіла HTTP-запиту ([FromBody])</param>
    /// <returns>Створений об'єкт зі згенерованим ID і заголовком Location (201 Created) або помилку валідації (400 Bad Request)</returns>
    [HttpPost]
    [Authorize(Roles = "Zookeeper,Admin")]
    [ProducesResponseType(typeof(AnimalDetailApiModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AnimalDetailApiModel>> CreateAnimal([FromBody] AnimalApiModel model)
    {
        _logger.LogInformation($"Creating new animal: {model.Name}");

        // Валідація обов'язкових текстових полів та віку
        if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.Species))
        {
            return BadRequest(new { message = "Name and Species are required" });
        }

        if (model.Age < 0)
        {
            return BadRequest(new { message = "Age cannot be negative" });
        }

        // Перевірка існування вольєра у БД, якщо передано непорожній EnclosureId (захист цілісності зовнішнього ключа)
        if (model.EnclosureId.HasValue && model.EnclosureId != Guid.Empty)
        {
            var enclosure = await _enclosureService.ReadAsync(model.EnclosureId.Value);
            if (enclosure == null)
            {
                _logger.LogWarning($"Enclosure not found with ID: {model.EnclosureId}");
                return BadRequest(new { message = $"Enclosure with ID {model.EnclosureId} not found" });
            }
        }

        // Формування моделі сутності з генерацією нового GUID
        var animal = new AnimalModel
        {
            Id = Guid.NewGuid(),
            Name = model.Name,
            Species = model.Species,
            Age = model.Age,
            EnclosureId = model.EnclosureId
        };

        var success = await _animalService.CreateAsync(animal);
        if (!success)
        {
            _logger.LogError($"Failed to create animal");
            return BadRequest(new { message = "Failed to create animal" });
        }

        var result = new AnimalDetailApiModel
        {
            Id = animal.Id,
            Name = animal.Name,
            Species = animal.Species,
            Age = animal.Age,
            EnclosureId = animal.EnclosureId,
            EnclosureName = null
        };

        // Повертає статус 201 Created, створений об'єкт та заголовок Location із посиланням на метод GetAnimalById
        return CreatedAtAction(nameof(GetAnimalById), new { id = animal.Id }, result);
    }

    /// <summary>
    /// Повністю оновлює дані існуючої тварини за її ID.
    /// </summary>
    /// <param name="id">Ідентифікатор тварини з маршруту запиту</param>
    /// <param name="model">Нові дані тварини</param>
    /// <returns>204 No Content при успіху, 404 Not Found якщо запис не знайдено, або 400 Bad Request при помилці валідації</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Zookeeper,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateAnimal(Guid id, [FromBody] AnimalApiModel model)
    {
        _logger.LogInformation($"Updating animal with ID: {id}");

        // Перевірка, чи існує тварина з вказаним ID
        var animal = await _animalService.ReadAsync(id);
        if (animal == null)
        {
            _logger.LogWarning($"Animal not found with ID: {id}");
            return NotFound(new { message = $"Animal with ID {id} not found" });
        }

        // Валідація оновлених полів
        if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.Species))
        {
            return BadRequest(new { message = "Name and Species are required" });
        }

        if (model.Age < 0)
        {
            return BadRequest(new { message = "Age cannot be negative" });
        }

        // Перевірка існування нового вольєра, якщо він вказаний
        if (model.EnclosureId.HasValue && model.EnclosureId != Guid.Empty)
        {
            var enclosure = await _enclosureService.ReadAsync(model.EnclosureId.Value);
            if (enclosure == null)
            {
                _logger.LogWarning($"Enclosure not found with ID: {model.EnclosureId}");
                return BadRequest(new { message = $"Enclosure with ID {model.EnclosureId} not found" });
            }
        }

        // Оновлення властивостей відстежуваної сутності
        animal.Name = model.Name;
        animal.Species = model.Species;
        animal.Age = model.Age;
        animal.EnclosureId = model.EnclosureId;

        var success = await _animalService.UpdateAsync(animal);
        if (!success)
        {
            _logger.LogError($"Failed to update animal with ID: {id}");
            return BadRequest(new { message = "Failed to update animal" });
        }

        // Стандартна відповідь для успішного PUT-запиту без тіла відповіді
        return NoContent();
    }

    /// <summary>
    /// Видаляє тварину з бази даних за її ідентифікатором.
    /// </summary>
    /// <param name="id">Ідентифікатор тварини для видалення</param>
    /// <returns>204 No Content при успішному видаленні або 404 Not Found, якщо тварину не знайдено</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteAnimal(Guid id)
    {
        _logger.LogInformation($"Deleting animal with ID: {id}");

        var animal = await _animalService.ReadAsync(id);
        if (animal == null)
        {
            _logger.LogWarning($"Animal not found with ID: {id}");
            return NotFound(new { message = $"Animal with ID {id} not found" });
        }

        var success = await _animalService.RemoveAsync(animal);
        if (!success)
        {
            _logger.LogError($"Failed to delete animal with ID: {id}");
            return BadRequest(new { message = "Failed to delete animal" });
        }

        return NoContent();
    }
}