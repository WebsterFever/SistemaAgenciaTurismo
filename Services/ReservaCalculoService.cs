namespace SistemaAgenciaTurismo.Services;

public static class ReservaCalculoService
{
    public static decimal CalcularTotal(int quantidadeDias, int precoDiaria)
    {
        if (quantidadeDias <= 0 || precoDiaria <= 0)
            throw new ArgumentOutOfRangeException("Dias e preço devem ser positivos.");

        Func<int, int, decimal> calcularTotal =
            (dias, preco) => (decimal)dias * preco;

        return calcularTotal(quantidadeDias, precoDiaria);
    }
}
