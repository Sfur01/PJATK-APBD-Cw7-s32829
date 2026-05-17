using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PJATK_APBD_CW7_S32829.Models;

public class PC
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(50)] public string Name { get; set; } = null!;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
}

public class ComponentType
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(30)] public string Abbreviation { get; set; } = null!;
    [Required, MaxLength(150)] public string Name { get; set; } = null!;
    public ICollection<Component> Components { get; set; } = new List<Component>();
}

public class ComponentManufacturer
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(30)] public string Abbreviation { get; set; } = null!;
    [Required, MaxLength(300)] public string FullName { get; set; } = null!;
    [Column(TypeName = "date")] public DateTime FoundationDate { get; set; }
    public ICollection<Component> Components { get; set; } = new List<Component>();
}

public class Component
{
    [Key, MaxLength(10)] public string Code { get; set; } = null!;
    [Required, MaxLength(300)] public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int ComponentManufacturersId { get; set; }
    [ForeignKey("ComponentManufacturersId")] public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
    public int ComponentTypesId { get; set; }
    [ForeignKey("ComponentTypesId")] public ComponentType ComponentType { get; set; } = null!;
    public ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
}

public class PCComponent
{
    public int PCId { get; set; }
    [ForeignKey("PCId")] public PC PC { get; set; } = null!;
    [MaxLength(10)] public string ComponentCode { get; set; } = null!;
    [ForeignKey("ComponentCode")] public Component Component { get; set; } = null!;
    public int Amount { get; set; }
}