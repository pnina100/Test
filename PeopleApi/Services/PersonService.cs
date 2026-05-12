using Microsoft.EntityFrameworkCore;
using PeopleApi.Data;
using PeopleApi.DTOs;
using PeopleApi.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace PeopleApi.Services;

public class PersonService : IPersonService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public PersonService(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<PersonDto> CreateAsync(CreatePersonDto dto)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

        var extension = Path.GetExtension(dto.Image.FileName).ToLower();

        if (!allowedExtensions.Contains(extension))
            throw new Exception("Invalid image format");

        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";

        var filePath = Path.Combine(uploadsFolder, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);

        await dto.Image.CopyToAsync(stream);

        var person = new Person
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Phone = dto.Phone,
            Email = dto.Email,
            ImagePath = $"/uploads/{fileName}",
            IsActive = dto.IsActive
        };

        _context.People.Add(person);

        await _context.SaveChangesAsync();

        return new PersonDto
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName,
            Phone = person.Phone,
            Email = person.Email,
            ImagePath = person.ImagePath,
            IsActive = person.IsActive
        };
    }

    public async Task<List<PersonDto>> GetAllAsync(bool? isActive)
    {
        var query = _context.People.AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        return await query
            .Select(x => new PersonDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                ImagePath = x.ImagePath,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task<List<PersonDto>> SearchAsync(string search)
    {
        var translated = TranslateKeyboard(search);

        return await _context.People
            .Where(x =>
                x.FirstName.Contains(search) ||
                x.LastName.Contains(search) ||
                x.FirstName.Contains(translated) ||
                x.LastName.Contains(translated))
            .Select(x => new PersonDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                ImagePath = x.ImagePath,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task<byte[]> ExportPdfAsync()
    {
        var people = await _context.People.ToListAsync();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(20);

                page.Header()
                    .Text("People List")
                    .FontSize(20);

                page.Content().Column(column =>
                {
                    foreach (var person in people)
                    {
                        column.Item().Text(
                            $"{person.FirstName} | {person.LastName} | {person.Phone} | {person.Email} | {(person.IsActive ? "Active" : "Inactive")}");
                    }
                });
            });
        }).GeneratePdf();
    }

    private string TranslateKeyboard(string input)
    {
        var map = new Dictionary<char, char>
    {
        {'q','/'},{'w','\''},{'e','ק'},{'r','ר'},{'t','א'},{'y','ט'},{'u','ו'},
        {'i','ן'},{'o','ם'},{'p','פ'},{'a','ש'},{'s','ד'},{'d','ג'},{'f','כ'},
        {'g','ע'},{'h','י'},{'j','ח'},{'k','ל'},{'l','ך'},{'z','ז'},{'x','ס'},
        {'c','ב'},{'v','ה'},{'b','נ'},{'n','מ'},{'m','צ'}
    };

        input = input.ToLower();

        return new string(
            input.Select(c =>
                map.ContainsKey(c) ? map[c] : c
            ).ToArray());
    }
}