using System.ComponentModel.DataAnnotations;

namespace PrintTrack.Data;

public class Product
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    [Required(ErrorMessage = "Enter a product name.")]
    [StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Enter a material.")]
    [StringLength(50)]
    public string Material { get; set; } = "";

    [Required(ErrorMessage = "Enter a color.")]
    [StringLength(50)]
    public string Color { get; set; } = "";
    [Range(typeof(decimal), "0.01", "999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Price must be between 0.01 and 999999.99.")]
    public decimal Price { get; set; }
}

