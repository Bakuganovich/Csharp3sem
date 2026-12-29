using System.Text.Json;
using System.Text.Json.Serialization;
using Kyrsach.Models;

namespace Kyrsach.Services;

/// <summary>Stores entities in a JSON file so they remain available after restart.</summary>
public sealed class JsonFileRepository<T> : IRepository<T> where T : WorkItem
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly object _sync = new();
    private List<T> _items;

    public JsonFileRepository(string filePath)
    {
        _filePath = Path.GetFullPath(filePath);
        _items = Load();
    }

    public IReadOnlyList<T> GetAll()
    {
        lock (_sync)
        {
            return _items.ToList();
        }
    }

    public T? GetById(Guid id)
    {
        lock (_sync)
        {
            return _items.FirstOrDefault(item => item.Id == id);
        }
    }

    public void Add(T item)
    {
        lock (_sync)
        {
            var updatedItems = new List<T>(_items) { item };
            Save(updatedItems);
            _items = updatedItems;
        }
    }

    public bool Update(T item)
    {
        lock (_sync)
        {
            var index = _items.FindIndex(existing => existing.Id == item.Id);
            if (index < 0)
            {
                return false;
            }

            var updatedItems = new List<T>(_items)
            {
                [index] = item
            };

            Save(updatedItems);
            _items = updatedItems;
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_sync)
        {
            var updatedItems = _items.Where(item => item.Id != id).ToList();
            if (updatedItems.Count == _items.Count)
            {
                return false;
            }

            Save(updatedItems);
            _items = updatedItems;
            return true;
        }
    }

    private List<T> Load()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions)
            ?? throw new InvalidDataException("Файл задач содержит пустое значение.");
    }

    private void Save(List<T> items)
    {
        var directory = Path.GetDirectoryName(_filePath)
            ?? throw new InvalidOperationException("Не удалось определить папку для файла данных.");

        Directory.CreateDirectory(directory);
        var temporaryPath = _filePath + ".tmp";
        var json = JsonSerializer.Serialize(items, JsonOptions);
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, _filePath, overwrite: true);
    }
}
