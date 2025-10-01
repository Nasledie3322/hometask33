using Task1;
 Account account = new Account(100.0);
 Console.Write("Vedi sumu popolneniya: ");
double depositAmount = Convert.ToDouble(Console.ReadLine());

        account.Deposit(depositAmount);


        Console.WriteLine("Balance: " + account.GetBalance());