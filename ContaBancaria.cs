using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace treino001
{
    internal class ContaBancaria
    {
        public string Nome {  get; private set; }
        private decimal Saldo { get; set; } = 1000;

        private readonly List<string> transacoes = new List<string>();

        public ContaBancaria(string nome)
        {
            Nome = nome;
        }


        public bool Sacar(decimal valor, bool registrarHistorico = true)
        {
            if (valor > Saldo)
            {
                return false;
            }
            else if (valor <= 0)
            {
                return false;
            }
            else
            {
                Saldo -= valor;
                if (registrarHistorico == true)
                {
                    RegistrarTransacao($"Saque de {valor:C2} realizado!!");
                }
                
                   return true;
                
            }
        }
        public bool Depositar(decimal valor, bool registrarHistorico = true)
        {

            if (valor > 0)
            {
                Saldo += valor;
                if (registrarHistorico == true)
                {
                    RegistrarTransacao($"Depósito de {valor:C2} realizado com sucesso");
                }
                return true;

            }
            else
            {
                return false;
            }
        }
        public IReadOnlyList<string> ObterHistorico()
        {
           return transacoes.AsReadOnly();
        }
        public bool Transferir(ContaBancaria contaDestino, decimal valor)
        {
         
            if (contaDestino == null)
            { 
                return false;
            }

            if (valor > Saldo || valor <= 0)
            {
                return false;
            }

            bool saque = Sacar(valor, false);
            if (saque == false)
            {
                return false;
            }
            bool deposito = contaDestino.Depositar(valor, false);

            if (deposito == false)
            {
                Depositar(valor, false);
                return false;
            }
            else
            {
                return true;
            }
        }

        public void RegistrarTransacao(string descricao)
        {
            transacoes.Add(descricao);
        }
        public decimal Consultar() => Saldo;
      

    }
}
