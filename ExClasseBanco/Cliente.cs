using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExClasseBanco
{
    ///
    internal class Cliente
    {

        public int ID { get; set; }
        public string Nome { get; set; }
        public double Saldo { get; set; }
        public string Endereco { get; set; }
        public DateTime DataNasc { get; set; }
        public DateTime Alteration { get;set; }
        private int Senha {  get; set; }
        public Cliente(int id,string nome,string endereco,DateTime dataNasc,int senha)
        {
            ID = id;
            Nome = nome;
            Saldo = 0;
            Endereco = endereco;
            DataNasc = dataNasc;
            Alteration = DateTime.Now;
            Senha = senha;
        }

        public void NovaSenha(Cliente user)
        {
            
            try
            {
                Console.Clear();
                Console.WriteLine("Digite a senha atual:");
                int auxSenha = int.Parse(Console.ReadLine());
                if(auxSenha == Senha)
                {
                    Console.WriteLine("Digite a nova senha:");
                    auxSenha = int.Parse(Console.ReadLine());
                    Console.WriteLine("Confirme a nova senha:");
                    int token = int.Parse(Console.ReadLine());
                    if(auxSenha == token)
                    {
                        DefinirSenha(auxSenha);
                    }
                    else
                    {
                        Console.WriteLine("Senhas diferentes!");
                        Console.ReadLine();
                        return;
                    }
                    MenuController menu = new();
                    
                    menu.MenuCliente(user);

                }
            }
            catch (Exception)
            { 
                throw new Exception("Erro - contatar o suporte");
            }
            
        }
        private void DefinirSenha(int auxSenha)
        {
            Senha = auxSenha;
            Console.WriteLine("Senha Definida!");
            Console.ReadLine();
        }
        public int VerificarSenha(int senha)
        {
            if(senha == Senha)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
