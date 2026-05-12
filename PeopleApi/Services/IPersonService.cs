using PeopleApi.DTOs;

namespace PeopleApi.Services;

public interface IPersonService
{
    Task<PersonDto> CreateAsync(CreatePersonDto dto);

    Task<List<PersonDto>> GetAllAsync(bool? isActive);

    Task<List<PersonDto>> SearchAsync(string name);

    Task<byte[]> ExportPdfAsync();
}