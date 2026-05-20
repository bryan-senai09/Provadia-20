namespace Nova_pasta__8_
{
    public class Professor : Pessoa
    {
        public decimal Salario { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"Professor: {Nome}, salário {Salario}");
        }
    }
}