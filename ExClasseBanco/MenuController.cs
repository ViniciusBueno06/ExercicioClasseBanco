using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExClasseBanco
{
    internal class MenuController
    {
        public void MenuCliente(Cliente user) {
            Operations operations = new Operations();
            Console.Clear();
            Notifications.NotificationHello(user.Nome);
            Console.WriteLine("1-Verificar Saldo");
            Console.WriteLine("2-Efetuar Deposito");
            Console.WriteLine("3-Efetuar Saque");
            Console.WriteLine("4-Alterar senha");
            int op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 1:
                    operations.VerificarSaldo(user);
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Digite o valor do deposito");
                    double valorDeposito = double.Parse(Console.ReadLine());
                    operations.EfetuarDeposito(user,valorDeposito);
                    break;
                case 4:
                    user.NovaSenha(user);
                    break;
            }


        }
    }
}
