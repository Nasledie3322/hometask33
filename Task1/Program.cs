using Task1;
 Account account = new Account(100.0);
 Console.Write("Введите сумму для пополнения: ");
double depositAmount = Convert.ToDouble(Console.ReadLine());

        account.Deposit(depositAmount);


        Console.WriteLine("Баланс: " + account.GetBalance());