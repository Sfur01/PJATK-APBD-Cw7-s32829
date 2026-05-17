using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_CW7_S32829.DTOs;
using PJATK_APBD_CW7_S32829.Services;

namespace PJATK_APBD_CW7_S32829.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PCsController : ControllerBase 
{
    private readonly IPcService _service;
    
    public PCsController(IPcService service) 
    { 
        _service = service; 
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetById(int id) 
    {
        var pc = await _service.GetByIdAsync(id);
        return pc != null ? Ok(pc) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create(PCRequestDto dto) 
    {
        var created = await _service.CreateAsync(dto);
        return Created($"api/pcs/{created.Id}", created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PCRequestDto dto) 
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated ? Ok(dto) : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) 
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}