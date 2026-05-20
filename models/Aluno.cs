namespace Nova_pasta__8_
{
    public class Aluno : Pessoa
    {
        public double Nota { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"Aluno: {Nome}, idade {Idade}, nota {Nota}");
        }
    }
}