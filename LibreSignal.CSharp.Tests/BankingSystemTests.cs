using LibreSignal.CSharp;
using Xunit;

namespace LibreSignal.CSharp.Tests;

public sealed class BankingSystemTests
{
    [Fact]
    public void CreateAccount_ReturnsFalseForDuplicate()
    {
        var bank = new BankingSystem();
        Assert.True(bank.CreateAccount(1, "acc1"));
        Assert.False(bank.CreateAccount(2, "acc1"));
        Assert.True(bank.CreateAccount(3, "acc2"));
    }

    [Fact]
    public void Deposit_UpdatesBalanceAndRejectsUnknownAccount()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        Assert.Equal(500, bank.Deposit(2, "acc1", 500));
        Assert.Equal(800, bank.Deposit(3, "acc1", 300));
        Assert.Null(bank.Deposit(4, "non_existent", 100));
    }

    [Fact]
    public void Transfer_ValidatesAccountsAndFunds()
    {
        var bank = new BankingSystem();
        Assert.True(bank.CreateAccount(1, "acc1"));
        Assert.True(bank.CreateAccount(2, "acc2"));
        Assert.Equal(1000, bank.Deposit(3, "acc1", 1000));
        Assert.Equal(700, bank.Transfer(4, "acc1", "acc2", 300));
        Assert.Null(bank.Transfer(5, "acc1", "acc2", 800));
        Assert.Null(bank.Transfer(6, "acc1", "non_existent", 100));
        Assert.Null(bank.Transfer(7, "acc1", "acc1", 100));
    }

    [Fact]
    public void Level1_Example()
    {
        var bank = new BankingSystem();
        Assert.True(bank.CreateAccount(1, "account1"));
        Assert.False(bank.CreateAccount(2, "account1"));
        Assert.True(bank.CreateAccount(3, "account2"));
        Assert.Null(bank.Deposit(4, "non_existent", 100));
        Assert.Equal(2700, bank.Deposit(5, "account1", 2700));
        Assert.Null(bank.Transfer(6, "account1", "account2", 2701));
        Assert.Equal(2500, bank.Transfer(7, "account1", "account2", 200));
    }

    [Fact]
    public void Level1_TransfersBetweenAccounts()
    {
        var bank = new BankingSystem();
        Assert.True(bank.CreateAccount(1, "A"));
        Assert.True(bank.CreateAccount(2, "B"));
        Assert.Equal(500, bank.Deposit(3, "A", 500));
        Assert.Equal(200, bank.Transfer(4, "A", "B", 300));
        Assert.Equal(500, bank.Deposit(5, "B", 200));
        Assert.Null(bank.Transfer(6, "B", "A", 600));
        Assert.Equal(100, bank.Transfer(7, "B", "A", 400));
    }

    [Fact]
    public void Level1_TransfersAfterDeposits()
    {
        var bank = new BankingSystem();
        Assert.True(bank.CreateAccount(1, "X"));
        Assert.Equal(1000, bank.Deposit(2, "X", 1000));
        Assert.True(bank.CreateAccount(3, "Y"));
        Assert.Equal(500, bank.Transfer(4, "X", "Y", 500));
        Assert.Null(bank.Transfer(5, "Y", "X", 600));
        Assert.Equal(800, bank.Deposit(6, "Y", 300));
        Assert.Equal(400, bank.Transfer(7, "Y", "X", 400));
    }

    [Fact]
    public void TopSpenders_EmptyAndZeroLimit()
    {
        var bank = new BankingSystem();
        Assert.Empty(bank.TopSpenders(1, 0));
        Assert.Empty(bank.TopSpenders(2, 5));
    }

    [Fact]
    public void TopSpenders_ReturnsAvailableAccounts()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        bank.Deposit(2, "acc1", 1000);
        bank.CreateAccount(3, "acc2");
        bank.Transfer(4, "acc1", "acc2", 500);
        Assert.Equal(new[] { "acc1(500)" }, bank.TopSpenders(5, 1));
    }

    [Fact]
    public void TopSpenders_BreaksTiesAlphabetically()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        bank.CreateAccount(2, "acc2");
        bank.CreateAccount(3, "acc3");
        bank.Deposit(4, "acc1", 1000);
        bank.Deposit(5, "acc2", 1500);
        bank.Deposit(6, "acc3", 1200);
        bank.Transfer(8, "acc2", "acc3", 500);
        bank.Transfer(7, "acc1", "acc2", 500);
        bank.Transfer(9, "acc3", "acc1", 300);
        Assert.Equal(new[] { "acc1(500)", "acc2(500)", "acc3(300)" }, bank.TopSpenders(10, 3));
    }

    [Fact]
    public void Pay_RejectsMissingAccountAndInsufficientFunds()
    {
        var bank = new BankingSystem();
        Assert.Null(bank.Pay(1, "non_existent", 100));
        Assert.Null(bank.GetPaymentStatus(2, "non_existent", "payment1"));
        bank.CreateAccount(3, "acc1");
        bank.Deposit(4, "acc1", 100);
        Assert.Null(bank.Pay(5, "acc1", 200));
    }

    [Fact]
    public void Pay_CountsAsOutgoingForTopSpenders()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        bank.Deposit(2, "acc1", 1000);
        Assert.Equal("payment1", bank.Pay(3, "acc1", 500));
        Assert.Equal("payment2", bank.Pay(4, "acc1", 300));
        bank.CreateAccount(5, "acc2");
        bank.Deposit(6, "acc2", 800);
        bank.Transfer(7, "acc2", "acc1", 200);
        Assert.Equal(new[] { "acc1(800)", "acc2(200)" }, bank.TopSpenders(5, 2));
    }

    [Fact]
    public void PaymentStatus_RequiresExistingAccountAndPayment()
    {
        var bank = new BankingSystem();
        Assert.Null(bank.GetPaymentStatus(1, "non_existent", "payment1"));
        bank.CreateAccount(2, "acc1");
        Assert.Null(bank.GetPaymentStatus(3, "acc1", "payment1"));
        bank.Deposit(4, "acc1", 1000);
        var paymentId = bank.Pay(5, "acc1", 500);
        Assert.Equal("payment1", paymentId);
        bank.CreateAccount(6, "acc2");
        Assert.Null(bank.GetPaymentStatus(7, "acc2", paymentId!));
    }

    [Fact]
    public void PaymentCashback_UpdatesStatusAndBalance()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        bank.Deposit(2, "acc1", 1000);
        var paymentId = bank.Pay(3, "acc1", 500);
        Assert.Equal("payment1", paymentId);
        Assert.Equal("IN_PROGRESS", bank.GetPaymentStatus(4, "acc1", paymentId!));
        bank.GetPaymentStatus(26 * 3600, "acc1", paymentId!);
        Assert.Equal("CASHBACK_RECEIVED", bank.GetPaymentStatus(24 * 60 * 60 * 1000 + 3, "acc1", paymentId!));
        Assert.Equal(510, bank.Deposit(28 * 60 * 60 * 1000, "acc1", 0));
    }

    [Fact]
    public void MergeAccounts_RejectsMissingAccounts()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc2");
        Assert.False(bank.MergeAccounts(2, "acc1", "acc2"));
        bank.CreateAccount(3, "acc1");
        Assert.False(bank.MergeAccounts(4, "acc1", "missing"));
    }

    [Fact]
    public void MergeAccounts_RetainsPendingCashbackAndPaymentStatus()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        bank.Deposit(2, "acc1", 1000);
        var paymentId = bank.Pay(3, "acc1", 500);
        bank.CreateAccount(4, "acc2");
        Assert.True(bank.MergeAccounts(5, "acc2", "acc1"));
        Assert.Equal("IN_PROGRESS", bank.GetPaymentStatus(6, "acc2", paymentId!));
        Assert.Equal("CASHBACK_RECEIVED", bank.GetPaymentStatus(24 * 60 * 60 * 1000 + 3, "acc2", paymentId!));
        Assert.Equal(510, bank.Deposit(24 * 60 * 60 * 1000 + 5, "acc2", 0));
    }

    [Fact]
    public void MergeAccounts_CombinesOutgoingTotals()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        bank.Deposit(2, "acc1", 1000);
        bank.Pay(3, "acc1", 500);
        bank.CreateAccount(4, "acc2");
        bank.Deposit(5, "acc2", 2000);
        bank.Pay(6, "acc2", 800);
        Assert.True(bank.MergeAccounts(7, "acc1", "acc2"));
        Assert.Equal(new[] { "acc1(1300)" }, bank.TopSpenders(8, 1));
    }

    [Fact]
    public void GetBalance_ReturnsHistoricalBalanceAcrossCashback()
    {
        var bank = new BankingSystem();
        bank.CreateAccount(1, "acc1");
        bank.Deposit(2, "acc1", 1000);
        bank.Pay(3, "acc1", 300);
        Assert.Equal(700, bank.GetBalance(4, "acc1", 3));
        Assert.Equal(700, bank.GetBalance(24 * 60 * 60 * 1000 + 5, "acc1", 24 * 60 * 60 * 1000 + 2));
        Assert.Equal(706, bank.GetBalance(24 * 60 * 60 * 1000 + 5, "acc1", 24 * 60 * 60 * 1000 + 3));
    }
}