using SQLite;
using SQLiteNetExtensions.Attributes;

namespace SQLApp_TDE.Model;

[Table("Compra")]
public class CCompra
{
    [PrimaryKey, AutoIncrement]
    public int CodigoCompra { get; set; }

    [NotNull]
    public DateTime DataCompra { get; set; }

    [NotNull]
    public decimal ValorTotal { get; set; }

    [ForeignKey(typeof(CCliente)), NotNull]
    public int CodigoCliente { get; set; }

    // Usado apenas para exibição na lista (não é coluna da tabela)
    [Ignore]
    public string NomeCliente { get; set; } = string.Empty;
}
