using System.ComponentModel.DataAnnotations;

namespace netdemoTarea5_JFVG.Models
{
    public class Planta
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        [Display(Name="Nombre")]
        public string Nombre { get; set; } = "";

        [StringLength(120)]
        [Display(Name="Origen")]
        public string? Origen { get; set; }

        [StringLength(120)]
        [Display(Name="Especie")]
        public string? Especie { get; set; }

        [Display(Name="Altura máxima (m)")]
        [Range(0, 100)]
        public decimal? AlturaMaxima { get; set; }

        [Display(Name="Notas")]
        [StringLength(2000)]
        public string? Notas { get; set; }

        [Display(Name="Imagen (URL)")]
        [Url]
        public string? ImagenUrl { get; set; }
    }
}
