namespace Nova_pasta__8_
{
    public class Diretor : Professor
    {
        public override void Apresentar()
        {
            Console.WriteLine($"Meu nome é {Nome}, sou Diretor, minha idade é {Idade}, e meu salário é {Salario}");
        }
    }
}