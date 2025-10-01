using System;

namespace Task1;

public class Account
{
double balance;

    public Account(double Balance)
    {
        balance = Balance;
    }

    public void Deposit(double amount)
    {
        balance += amount;
    }

    public double GetBalance()
    {
        return balance;
    }
}
