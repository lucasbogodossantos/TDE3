using SQLite;

namespace SQLApp_TDE.Model;

[Table("Produto")]
public class CProduto
{
    [PrimaryKey, AutoIncrement]
    public int CodigoProduto { get; set; }

    [NotNull, MaxLength(50)]
    public string NomeProduto { get; set; } = string.Empty;

    [NotNull, MaxLength(50)]
    public string Tipo { get; set; } = string.Empty;

    [NotNull]
    public decimal Preco { get; set; }

    [NotNull]
    public int QtdEstoque { get; set; }

    // Texto exibido no Picker da página de compra (não é coluna da tabela)
    [Ignore]
    public string Descricao => $"{NomeProduto} - R$ {Preco:F2} (estoque: {QtdEstoque})";
}
