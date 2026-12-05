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

        private decimal Saldo { get; set; } = 1000;

        private readonly List<string> transacoes = new List<string>();


        public bool Sacar(decimal valor)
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
                transacoes.Add($"Saque de {valor:C2} realizado!!");
                return true;

            }
        }
        public bool Depositar(decimal valor)
        {

            if (valor > 0)
            {
                Saldo += valor;
                transacoes.Add($"Depósito de {valor:C2} realizado com sucesso");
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

            bool saque = Sacar(valor);
            if (saque == false)
            {
                return false;
            }
            bool deposito = contaDestino.Depositar(valor);

            if (deposito == false)
            {
                Depositar(valor);
                return false;
            }
            else
            {


                return true;
            }
        }
        public decimal Consultar() => Saldo;
      

    }
}
