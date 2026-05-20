// using Nova_pasta__8_;

// Pessoa pessoa = new Pessoa();
// Professor professor = new Professor();
// Aluno aluno = new Aluno();
// Diretor diretor = new Diretor();

// aluno.Nota = 8;

// professor.Salario = 4500m;
// diretor.Salario = 7000m;

// aluno.Nome = "Bryan";
// professor.Nome = "Paulo";
// diretor.Nome = "Pablo";

// aluno.Idade = 16;
// professor.Idade = 45;
// diretor.Idade = 61;

// aluno.Apresentar();
// professor.Apresentar();
// diretor.Apresentar();

      using System;
using System.Collections.Generic;

namespace Nova_pasta__8_
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Funcionario> funcionarios = new List<Funcionario>();

            Gerente gerente = new Gerente();
            gerente.Nome = "Wendell";
            gerente.Salario = 5000;

            Desenvolvedor desenvolvedor = new Desenvolvedor();
            desenvolvedor.Nome = "Lucas";
            desenvolvedor.Salario = 3000;

            Estagiario estagiario = new Estagiario();
            estagiario.Nome = "Bryan";
            estagiario.Salario = 1000;

            funcionarios.Add(gerente);
            funcionarios.Add(desenvolvedor);
            funcionarios.Add(estagiario);

            foreach (Funcionario f in funcionarios)
            {
                Console.WriteLine($"Nome: {f.Nome}");
                Console.WriteLine($"Bônus: {f.CalcularBonus()}");
                Console.WriteLine("-------------------");
            }
        }
    }
}
    
        
