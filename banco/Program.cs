namespace banco
{
    internal class Program
    {
       public static void Main(string[] args) {
            ContaCorrente contalucas=new ContaCorrente();
            ContaCorrente contaana=new ContaCorrente();
            ContaCorrente contafernando=new ContaCorrente();

            contalucas.Titular = "lucas";
            contalucas.numero = "101012";

            contaana.Titular = "ana";
            contaana.numero = "101013";

            contafernando.Titular = "fernando";
            contafernando.numero = "101014";

            Console.WriteLine("digite o valor");

    }
}
