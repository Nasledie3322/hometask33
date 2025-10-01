using Task2;
Account account1 = new Account(1000.0);

Account account2 = new Account(1000.0);
 Console.Write("Введите сумму для пополнения: ");
double depositAmount = Convert.ToDouble(Console.ReadLine());

        account1.WithDraw(depositAmount);
        account2.Deposit(depositAmount);


        Console.WriteLine("Heikki's account Баланс1: " + account1.GetBalance());
        Console.WriteLine("Personal account Баланс2: " + account2.GetBalance());