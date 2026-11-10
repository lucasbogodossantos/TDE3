using SQLite;
using SQLiteNetExtensions.Attributes;

namespace SQLApp_TDE.Model;

[Table("ItemCompra")]
public class CItemCompra
{
    [PrimaryKey, AutoIncrement]
    public int CodigoItem { get; set; }

    [ForeignKey(typeof(CProduto)), NotNull]
    public int CodigoProduto { get; set; }

    [ForeignKey(typeof(CCompra)), NotNull]
    public int CodigoCompra { get; set; }

    [NotNull]
    public int Quantidade { get; set; }

    [NotNull]
    public decimal ValorParcial { get; set; }

    // Usado apenas para exibição na lista (não é coluna da tabela)
    [Ignore]
    public string NomeProduto { get; set; } = string.Empty;
}
