using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ex
{
    internal class Program
    {
        static void Main(string[] args)
        {


            int opcao = 0;

            while (opcao != 4)

            {

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░
██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗
██████╦╝███████║██╔██╗██║██║░░██║███████║
██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║
██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║
╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝");

                Console.ResetColor();

                Console.WriteLine("\n 1 - Álbum");

                Console.WriteLine("\n 2 - Integrantes");

                Console.WriteLine("\n 3 - Turnês");

                Console.WriteLine("\n 4 - Sair");

                opcao = int.Parse(Console.ReadLine());

                switch (opcao)

                {

                    case 1:

                        album();

                        break;

                    case 2:

                        integrantes();

                        break;

                    case 3:

                        turnes();

                        break;

                    case 4:

                        break;

                    default:

                        Console.ForegroundColor = ConsoleColor.Red;

                        Console.WriteLine("\n Opção invalida!, Tente novamente.");

                        Console.ResetColor();

                        Thread.Sleep(1000);

                        break;

                }

            }
        }

            static void album()

            {

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine(@"
██╗███╗░░██╗████████╗███████╗░██████╗░██████╗░░█████╗░███╗░░██╗████████╗███████╗░██████╗
██║████╗░██║╚══██╔══╝██╔════╝██╔════╝░██╔══██╗██╔══██╗████╗░██║╚══██╔══╝██╔════╝██╔════╝
██║██╔██╗██║░░░██║░░░█████╗░░██║░░██╗░██████╔╝███████║██╔██╗██║░░░██║░░░█████╗░░╚█████╗░
██║██║╚████║░░░██║░░░██╔══╝░░██║░░╚██╗██╔══██╗██╔══██║██║╚████║░░░██║░░░██╔══╝░░░╚═══██╗
██║██║░╚███║░░░██║░░░███████╗╚██████╔╝██║░░██║██║░░██║██║░╚███║░░░██║░░░███████╗██████╔╝
╚═╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝░╚═════╝░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝╚═════╝░");

                Console.ResetColor();

                Console.WriteLine("\n Nome: ");

                string nome = Console.ReadLine();

                Console.WriteLine("\n Quantidade de músicas:");

                int quantidademusicas = int.Parse(Console.ReadLine());

                for (int i = 1; i <= quantidademusicas; i++)

                {

                    Console.WriteLine($"\n Nome da {i} música:");

                    Console.ReadLine();

                }

                Console.WriteLine("Cadastro finalizado!!!");

                Thread.Sleep(1000);

            }

            static void integrantes()

            {

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine(@"
████████╗██╗░░░██╗██████╗░███╗░░██╗███████╗░██████╗
╚══██╔══╝██║░░░██║██╔══██╗████╗░██║██╔════╝██╔════╝
░░░██║░░░██║░░░██║██████╔╝██╔██╗██║█████╗░░╚█████╗░
░░░██║░░░██║░░░██║██╔══██╗██║╚████║██╔══╝░░░╚═══██╗
░░░██║░░░╚██████╔╝██║░░██║██║░╚███║███████╗██████╔╝
░░░╚═╝░░░░╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚══════╝╚═════╝░");

                Console.ResetColor();

                Console.WriteLine("\n Nome:");

                Console.ReadLine();

                Console.WriteLine("\n Idade:");

                string idade = Console.ReadLine();

                Console.WriteLine("\n Gostos:");

                Console.ReadLine();

                Console.WriteLine("Cadastro finalizado!!!");

                Thread.Sleep(1000);

            }

            static void turnes()

            {

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine(@"
░██████╗░█████╗░██╗██████╗░
██╔════╝██╔══██╗██║██╔══██╗
╚█████╗░███████║██║██████╔╝
░╚═══██╗██╔══██║██║██╔══██╗
██████╔╝██║░░██║██║██║░░██║
╚═════╝░╚═╝░░╚═╝╚═╝╚═╝░░╚═╝  ");

                Console.ResetColor();


                Console.WriteLine("\n Quais turnês:");

                Console.ReadLine();

                Console.WriteLine("\n País:");

                Console.ReadLine();

                Console.WriteLine("\n Cidade:");

                Console.ReadLine();

                Console.WriteLine("Cadastro finalizado!!!");

                Thread.Sleep(1000);

            }

        }

    }



   
