using System.ComponentModel.DataAnnotations;

namespace VikingsValhalla.Client.Models;

public class Viking
{
    public int Id { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;
    [Required(ErrorMessage = "El número de batallas ganadas es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "Debe ser un número positivo.")]
    public int NumeroBatallasGanadas { get; set; }
    [Required(ErrorMessage = "Los años de servicio son obligatorios.")]
    [Range(0, int.MaxValue, ErrorMessage = "Debe ser un número positivo.")]
    public int AniosServicio { get; set; }
    public bool SacrificiosADioses { get; set; }
    public bool HazañaEspecial { get; set; }
    [Required(ErrorMessage = "El arma favorita es obligatoria.")]
    [StringLength(50, ErrorMessage = "El arma favorita no puede exceder 50 caracteres.")]
    public string ArmaFavorita { get; set; } = string.Empty;
    [Required(ErrorMessage = "El nivel de honor es obligatorio.")]
    public NivelHonor NivelHonor { get; set; }
    [Required(ErrorMessage = "La causa de muerte gloriosa es obligatoria.")]
    [StringLength(255, ErrorMessage = "La causa de muerte no puede exceder 255 caracteres.")]
    public string CausaMuerteGloriosa { get; set; } = string.Empty;
    [Required(ErrorMessage = "La categoría de dios es obligatoria.")]
    public CategoriaDios CategoriaDios { get; set; }
    
    // Calculated properties from API
    public string Categoria { get; set; } = string.Empty;
    public int PuntajeTotal { get; set; }
    public bool Aprobado { get; set; }
}

public enum NivelHonor
{
    Bajo = 0,
    Medio = 1,
    Alto = 2
}

public enum CategoriaDios
{
    GuerrerosDeThor = 0,
    GuerrerosDeFreyja = 1,
    GuerrerosDeOdin = 2
}