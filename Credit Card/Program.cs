using System;

class CreditCard
{ 
    public string CardNumber { get; private set; }
    public string OwnerFullName { get; private set; }
    public DateTime ExpirationDate { get; private set; }
    private string _pin;
    public decimal CreditLimit { get; private set; }
    public decimal Balance { get; private set; }
    public decimal TargetAmount { get; private set; }

    public event Action<decimal>? OnAccountReplenished;
    public event Action<decimal>? OnMoneySpent;
    public event Action? OnCreditMoneyStarted;
    public event Action<decimal>? OnTargetAmountReached;
    public event Action<decimal>? OnPinChanged;
}