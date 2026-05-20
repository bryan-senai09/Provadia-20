using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nova_pasta__8_
{
    
        public class Estagiario : Funcionario
    {
       public override double CalcularBonus(){
        return Salario *  0.5; 
       } 
    }
    }