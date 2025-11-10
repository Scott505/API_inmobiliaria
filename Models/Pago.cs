namespace ApiNet.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Pago
{
    [Key] public int IdPago { get; set; }

    public int NroPago { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Importe { get; set; }

    public int IdContrato { get; set; }
    [ForeignKey("IdContrato")]
    public Contrato Contrato { get; set; }
}
