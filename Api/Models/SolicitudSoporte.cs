using System;
using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class SolicitudSoporte
    {
        public SolicitudSoporte()
        {
            Estado = "Pendiente";
            FechaRegistro = DateTime.Now;
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo válido.")]
        public string Correo { get; set; }

      
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [MinLength(10, ErrorMessage = "La descripción debe tener al menos 10 caracteres.")]
        [MaxLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha de solicitud es obligatoria.")]
        public DateTime FechaSolicitud { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string Estado { get; set; }

        public DateTime FechaRegistro { get; set; }
        public string AreaSolicitante { get; set; }
        public string TipoProblema { get; set; }
        public string Prioridad { get; set; }
    }
}