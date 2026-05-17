using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_CW7_S32829.DTOs;

public class PCRequestDto 
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;
    
    [Range(0.1, 1000)]
    public float Weight { get; set; }
    
    [Range(0, 120)]
    public int Warranty { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}

public class PCResponseDto 
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}