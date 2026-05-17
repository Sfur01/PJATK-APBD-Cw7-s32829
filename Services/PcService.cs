using PJATK_APBD_CW7_S32829.Data;
using PJATK_APBD_CW7_S32829.DTOs;
using PJATK_APBD_CW7_S32829.Models;
using Microsoft.EntityFrameworkCore;

namespace PJATK_APBD_CW7_S32829.Services;

public interface IPcService 
{
    Task<List<PCResponseDto>> GetAllAsync();
    Task<object?> GetByIdAsync(int id);
    Task<PCResponseDto> CreateAsync(PCRequestDto dto);
    Task<bool> UpdateAsync(int id, PCRequestDto dto);
    Task<bool> DeleteAsync(int id);
}

public class PcService : IPcService 
{
    private readonly AppDbContext _context;
    
    public PcService(AppDbContext context) 
    { 
        _context = context; 
    }

    public async Task<List<PCResponseDto>> GetAllAsync() 
    {
        return await _context.PCs.Select(p => new PCResponseDto 
        {
            Id = p.Id, Name = p.Name, Weight = p.Weight, Warranty = p.Warranty, CreatedAt = p.CreatedAt, Stock = p.Stock
        }).ToListAsync();
    }

    public async Task<object?> GetByIdAsync(int id) 
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents).ThenInclude(pc => pc.Component).ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.PCComponents).ThenInclude(pc => pc.Component).ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null) return null;

        return new 
        {
            pc.Id, pc.Name, pc.Weight, pc.Warranty, pc.CreatedAt, pc.Stock,
            Components = pc.PCComponents.Select(c => new 
            {
                c.Amount,
                Component = new 
                {
                    c.Component.Code, c.Component.Name, c.Component.Description,
                    Manufacturer = new { c.Component.ComponentManufacturer.Id, c.Component.ComponentManufacturer.Abbreviation, c.Component.ComponentManufacturer.FullName, c.Component.ComponentManufacturer.FoundationDate },
                    Type = new { c.Component.ComponentType.Id, c.Component.ComponentType.Abbreviation, c.Component.ComponentType.Name }
                }
            })
        };
    }

    public async Task<PCResponseDto> CreateAsync(PCRequestDto dto) 
    {
        var pc = new PC { Name = dto.Name, Weight = dto.Weight, Warranty = dto.Warranty, CreatedAt = dto.CreatedAt, Stock = dto.Stock };
        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();
        return new PCResponseDto { Id = pc.Id, Name = pc.Name, Weight = pc.Weight, Warranty = pc.Warranty, CreatedAt = pc.CreatedAt, Stock = pc.Stock };
    }

    public async Task<bool> UpdateAsync(int id, PCRequestDto dto) 
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;
        
        pc.Name = dto.Name; pc.Weight = dto.Weight; pc.Warranty = dto.Warranty; pc.CreatedAt = dto.CreatedAt; pc.Stock = dto.Stock;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) 
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;
        
        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}