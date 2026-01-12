namespace Shared.DTOS;

public class RegistroDataDto
{
    public int Id { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public DateTime Hora { get; set; }
}