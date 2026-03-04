using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banco
    public class ContaCorrente
{
    public string Titular, numero;
    private double Saldo;

    public double getSaldo()
    {
        return Saldo;
    }
    public void Depositar(double valor)
    {
        Saldo = Saldo + valor;
    }
}
}
