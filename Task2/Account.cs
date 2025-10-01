using System;
using System.Threading.Tasks.Dataflow;

namespace Task2;

public class Account
{
    double _balance;
    public Account(double balance)
    {
        _balance = balance;
    }
    public void Deposit(double amount)
    {
        _balance += amount;
    }
    public void WithDraw(double amount)
    {
        _balance -= amount;
    }
    public double GetBalance()
    {
        return _balance;
     }
}
