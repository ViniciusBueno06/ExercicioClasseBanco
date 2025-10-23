using ExClasseBanco;
using System;
using System.ComponentModel.Design;

namespace ExClasseBanco
{
    class SistemaBanco
    {
        
        static void Main(string[] args)
        {
            Cliente ClienteTeste = new Cliente(220, "Vinicius Bueno Germiniani","Rua Joaquim 32", new DateTime(2006, 8, 6),2020);
            MenuController menu = new MenuController();
            menu.MenuCliente(ClienteTeste);
        }
    }
}