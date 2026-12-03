using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models;

public class ContactForm
{
    [Required(ErrorMessage = "Dime tu nombre."), StringLength(80)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Necesito un email para poder responderte."),
     EmailAddress(ErrorMessage = "Ese email no parece válido."),
     StringLength(120)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escribe tu mensaje."),
     StringLength(4000, MinimumLength = 10, ErrorMessage = "El mensaje debe tener entre 10 y 4000 caracteres.")]
    public string Message { get; set; } = "";

    // Campo señuelo anti-spam: las personas no lo ven, los bots sí lo rellenan.
    public string? Website { get; set; }
}
