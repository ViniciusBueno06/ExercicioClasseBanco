using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ExClasseBanco
{
    internal class Operations
    {
        public void VerificarSaldo(Cliente user)
        {
            Console.Clear();
            Console.WriteLine("Digite a senha de acesso");
            int token = user.VerificarSenha(int.Parse(Console.ReadLine()));
            if (token == 1)
            {
                Console.Clear();
                Console.WriteLine("Saldo Disponivel: " + user.Saldo);
                Console.WriteLine("Ultima Alteração :" + user.Alteration);
                Console.ReadLine();
            }
            else if (token == 0)
            {
                Console.Clear();
                Console.WriteLine("Senha incorreta");
                Console.ReadLine();
            }
            MenuController menu = new MenuController();
            menu.MenuCliente(user);        
        }
        public void EfetuarDeposito(Cliente user,double valorDeposito)
        {
            Console.Clear();
            Console.WriteLine("Digite a senha de acesso");
            int token = user.VerificarSenha(int.Parse(Console.ReadLine()));
            if (token == 1)
            {
                user.Saldo += valorDeposito;
                user.Alteration = DateTime.Now;
                Console.WriteLine("Deposito efetuado no valor de R$:" + valorDeposito + "!");
                Console.ReadLine();
            }
            else if (token == 0)
            {
                Console.Clear();
                Console.WriteLine("Senha incorreta");
                Console.ReadLine();
            }
            MenuController menu = new MenuController();
            menu.MenuCliente(user);

        }
    }
}
