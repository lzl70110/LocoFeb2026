using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Loco.GCommon.EntityValidationConstants.Fuel;
 using  Loco.GCommon.Enums;
namespace Loco.Data.Models;

public class Fuel
{
    [Key] public int Id { get; set; }
    [ForeignKey(nameof(Locomotive))] public int LocoId { get; set; }
    public Locomotive Locomotive { get; set; } = null!;
    public DateOnly Date { get; set; }

    [Column(TypeName = Dec)] public decimal InitialFuel { get; set; }

    [Column(TypeName = Dec)] public decimal FinalFuel { get; set; }

    [Column(TypeName = Dec)] public decimal Consumption { get; set; }

    [Column(TypeName = Dec)] public decimal Refueled { get; set; }

    public DateOnly CreatedOn { get; set; }
    public string? CreatedBy { get; set; }

    [StringLength(NoteMaxLength)] public string? Note { get; set; }
}