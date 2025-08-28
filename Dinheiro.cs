// a "ideia" de Dinheiro
// o que dinheiro armazena?
// quantidade de centavos
// quais são as operações sobre dinheiro?
// soma, subtrai, multiplicar,
// yyyy-mm-dd (ISO)
// modelar: depende do domínio (área onde se está a idéia)
public class Dinheiro
{
    // atributo
    private int _centavos; // encapsulado

    // construtor privado
    private Dinheiro(int centavos)
    {
        _centavos = centavos;
    }

    // construtor new Dinheiro(2, 50)
    public Dinheiro(int reais, int centavos)
    {
        _centavos = centavos + reais * 100;
    }

    // Propriedade (=> fat arrow)
    public decimal Valor => _centavos / 100m;
    /*
    public decimal Valor
    {
        get
        {
            return _centavos / 100m;
        }
    }
    */
    // Representação String (textual)
    // sobreposição
    public override string ToString()
    {
        // formatação (string interpolation)
        // FLOAT com duas casas decimais
        return $"R$ {Valor:F2}"; // R$ 2.50
        // "No braço"
        return "R$ " + (_centavos / 100) + "," + (_centavos % 100);
    }

    // Igualdade (equivalência) precisa escrever o Equals
    public override bool Equals(object? qualquerCoisa)
    {
        if (qualquerCoisa is Dinheiro outroDinheiro)
        {
            // d1.Equals(d3) d1 é o this, d3 é outro
            // d3.Equals(d1) d3 é o this, d1 é outro
            return this._centavos == outroDinheiro._centavos;
        }
        return false;
    }

    public static Dinheiro operator +(Dinheiro a, Dinheiro b) => new(a._centavos + b._centavos);
    

    public static Dinheiro operator +(Dinheiro d, int centavos) => new(d._centavos + centavos);

    public static bool operator ==(Dinheiro a, Dinheiro b) => a._centavos == b._centavos;

    public static bool operator !=(Dinheiro a, Dinheiro b) => a._centavos != b._centavos;


    public Dinheiro Somar(Dinheiro outro)
    {
        int total = this._centavos + outro._centavos;
        return new Dinheiro(total);
    }

}
