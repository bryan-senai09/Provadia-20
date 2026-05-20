namespace Nova_pasta__8_
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public virtual void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}, idade: {Idade}");
        }
    }
}