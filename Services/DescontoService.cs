using SistemaAgenciaTurismo.Delegates;
namespace SistemaAgenciaTurismo.Services;
public static class DescontoService
{
    public static decimal Calcular(decimal preco)
    {
        if (preco < 0) throw new ArgumentOutOfRangeException(nameof(preco));
        CalculateDelegate desconto = valor => Math.Round(valor * 0.90m, 2, MidpointRounding.AwayFromZero);
        return desconto(preco);
    }
}