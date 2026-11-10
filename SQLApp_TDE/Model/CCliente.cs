using SQLite;

namespace SQLApp_TDE.Model;

[Table("Cliente")]
public class CCliente
{
    [PrimaryKey, AutoIncrement]
    public int CodigoCliente { get; set; }

    [NotNull, MaxLength(50)]
    public string Nome { get; set; } = string.Empty;

    // INT(10) no modelo lógico: long porque 10 dígitos podem ultrapassar o limite de int
    [NotNull, Unique]
    public long RG { get; set; }

    [NotNull, MaxLength(14)]
    public string Telefone { get; set; } = string.Empty;
}
