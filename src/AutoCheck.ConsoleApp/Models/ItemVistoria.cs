namespace AutoCheck.ConsoleApp.Models;

public class ItemVistoria
{
    public string Nome { get; set; }
    public string Status { get; private set; }

    public ItemVistoria(string nome, string status)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do item é obrigatório.", nameof(nome));
        }

        this.Nome = nome.Trim();
        this.Status = NormalizarStatus(status);
    }

    private static string NormalizarStatus(string status)
    {
        if (string.Equals(status, "Bom", StringComparison.OrdinalIgnoreCase))
        {
            return "Bom";
        }

        if (string.Equals(status, "Regular", StringComparison.OrdinalIgnoreCase))
        {
            return "Regular";
        }

        if (string.Equals(status, "Ruim", StringComparison.OrdinalIgnoreCase))
        {
            return "Ruim";
        }

        throw new ArgumentException(
            "Status inválido. Os valores aceitos são: Bom, Regular ou Ruim.",
            nameof(status));
    }
}
