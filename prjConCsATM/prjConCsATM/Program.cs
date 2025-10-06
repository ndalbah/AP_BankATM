using System;
using static final.EmptyClass;

namespace final
{
    public static class EmptyClass
    {
        public struct Account
        {
            public string accNum;
            public string name;
            public string nip;
            public double solde;
        }
        static void Main(string[] args)
        {
            Account[] tabAccounts = new Account[200];
            Int16 i = 0, nbAcc, choice;
            string account, nip;
            double deposit, withdraw;
            StreamReader myfile = new StreamReader("accounts.txt");

            while (myfile.EndOfStream == false)
            {
                tabAccounts[i].accNum = myfile.ReadLine();
                tabAccounts[i].name = myfile.ReadLine();
                tabAccounts[i].nip = myfile.ReadLine();
                tabAccounts[i].solde = Convert.ToDouble(myfile.ReadLine());
                i++;
            }
            nbAcc = i;
            myfile.Close();

            displayTitle("banque royale", "Guichet Automatique Bancaire");


            account = getAccount();

            for (int I = 0; I < nbAcc; I++)
            {
                if (account.ToUpper() == tabAccounts[I].accNum)
                {
                    Console.WriteLine("\n\tBienvenue " + tabAccounts[I].name);

                    nip = getNip();

                    if (nip == tabAccounts[I].nip)
                    {
                        choice = displayMenu();

                        switch (choice)
                        {

                            case 1:
                                deposit = getDeposit();
                                tabAccounts[I].solde += deposit;
                                Console.WriteLine("\n--- la transaction a reussi ---");
                                displayInfo(tabAccounts[I]);
                                break;

                            case 2:
                                withdraw = getWithdraw(tabAccounts[I]);
                                tabAccounts[I].solde -= withdraw;
                                Console.WriteLine("\n--- la transaction a reussi ---");
                                displayInfo(tabAccounts[I]);
                                break;

                            default:
                                displayInfo(tabAccounts[I]);
                                break;
                        }
                        break;
                    }

                    else
                    {
                        Console.WriteLine("NIP Incorrect");
                        break;
                    }

                }
                else if (I == nbAcc - 1)
                {
                    Console.WriteLine("Impossible de trouver un compte");
                }
            }

            StreamWriter myfile2 = new StreamWriter("accounts.txt");
            for (Int16 k = 0; k < nbAcc; k++)
            {
                myfile2.WriteLine(tabAccounts[k].accNum);
                myfile2.WriteLine(tabAccounts[k].name);
                myfile2.WriteLine(tabAccounts[k].nip);
                myfile2.WriteLine(tabAccounts[k].solde);
            }
            myfile2.Close();
            
        }
        public static void displayTitle(string title, string subtitle)
        {
            Console.WriteLine("\t\t" + title.ToUpper());
            Console.WriteLine("\t\t-------------");
            Console.WriteLine("\t" + subtitle);
            Console.WriteLine("\t-----------------------------\n");
        }

        public static string getAccount()
        {
            string acc;
            do
            {
                Console.Write("Entrez votre numero de compte : ");
                acc = Console.ReadLine();
            } while (acc == "");

            return acc;
        }

        public static string getNip()
        {
            string nip;
            do
            {
                Console.Write("Entrez votre nip : ");
                nip = Console.ReadLine();
            } while (nip == "");

            return nip;
        }

        public static Int16 displayMenu()
        {
            Int16 choice;

            Console.WriteLine("\nChoisir votre Transaction : ");
            Console.WriteLine("\t1 - Pour Deposer");
            Console.WriteLine("\t2 - Pour Retirer");
            Console.WriteLine("\t3 - Pour Consulter");
            do
            {
                Console.Write("Entrez votre choix : ");
                choice = Convert.ToInt16(Console.ReadLine());
            } while (choice < 1 || choice > 3);
            return choice;

        }

        public static double getDeposit()
        {
            double deposit;
            do
            {
                Console.Write("\nEntrez le montant a deposer $ : ");
                deposit = Convert.ToDouble(Console.ReadLine());
            } while (deposit < 2 || deposit > 20000);
            return deposit;
        }

        public static double getWithdraw(Account account)
        {
            double withdraw;
            do
            {
                Console.Write("\nEntrez le montant a retirer $ : ");
                withdraw = Convert.ToDouble(Console.ReadLine());
            } while (!(withdraw >= 20 && withdraw % 20 == 0 && withdraw < 500 && withdraw < account.solde));
            return withdraw;
        }

        public static void displayInfo(Account account)
        {
            Console.WriteLine("\nLes infos du compte");
            Console.WriteLine("\tNumero : " + account.accNum);
            Console.WriteLine("\tClient : " + account.name);
            Console.WriteLine("\tNip : " + account.nip);
            Console.WriteLine("\tSolde $ : " + account.solde);
            Console.WriteLine("\n\nMerci d'avoir utiliser nos services");
        }
    }
}