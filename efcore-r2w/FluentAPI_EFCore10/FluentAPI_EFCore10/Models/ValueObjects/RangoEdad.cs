namespace FluentAPI_EFCore10.Models.ValueObjects;

public class RangoEdad
{
    public int Minima { get; private set; }
    public int Maxima { get; private set; }

    public RangoEdad(int minima, int maxima)
    {
        if (minima < 0 || maxima < minima)
            throw new ArgumentOutOfRangeException("Rango de edad no válido.");

        Minima = minima; Maxima = maxima;
    }

    public override string ToString() => $"{Minima}-{Maxima}";

    public static RangoEdad Parse(string valor)
    {
        var partes = valor.Split('-');
        return new RangoEdad(int.Parse(partes[0]), int.Parse(partes[1]));
    }
}
