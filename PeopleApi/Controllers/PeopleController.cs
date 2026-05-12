using Microsoft.AspNetCore.Mvc;
using PeopleApi.DTOs;
using PeopleApi.Services;

namespace PeopleApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PeopleController : ControllerBase
{
    private readonly IPersonService _service;

    public PeopleController(IPersonService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreatePersonDto dto)
    {
        var result = await _service.CreateAsync(dto);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive)
    {
        var result = await _service.GetAllAsync(isActive);

        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string name)
    {
        return Ok(await _service.SearchAsync(name));
    }

    [HttpGet("export-pdf")]
    public async Task<IActionResult> ExportPdf()
    {
        var pdf = await _service.ExportPdfAsync();

        return File(pdf, "application/pdf", "people.pdf");
    }
}