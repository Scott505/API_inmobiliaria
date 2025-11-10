using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Contrato
{
    [Key]
    public int IdContrato { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFinalizacion { get; set; }
    public double MontoAlquiler { get; set; }
    public bool Estado { get; set; }
    public int IdInquilino { get; set; }
    public int IdInmueble { get; set; }
    public Inquilino Inquilino { get; set; }
    public Inmueble Inmueble { get; set; }
}
