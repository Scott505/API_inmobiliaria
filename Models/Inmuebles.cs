using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Inmueble
{
    [Key]
    public int IdInmueble { get; set; }
    public string Direccion { get; set; }
    public string Uso { get; set; }
    public string Tipo { get; set; }
    public int Ambientes { get; set; }
    public double Superficie { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public double Valor { get; set; }
    public byte[] Imagen { get; set; }
    public bool Disponible { get; set; }
    public int IdPropietario { get; set; }
    [ForeignKey("IdPropietario")]
    public Propietario Duenio { get; set; } 
    public bool TieneContratoVigente { get; set; }
}
