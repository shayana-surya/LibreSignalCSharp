namespace LibreSignal.CSharp;

/// <summary>API contract for the bank-system tests; challenge behavior is intentionally unimplemented.</summary>
public sealed class BankingSystem
{
    public bool CreateAccount(long timestamp, string accountId) => throw new NotImplementedException();
    public long? Deposit(long timestamp, string accountId, long amount) => throw new NotImplementedException();
    public long? Transfer(long timestamp, string sourceAccountId, string targetAccountId, long amount) => throw new NotImplementedException();
    public IReadOnlyList<string> TopSpenders(long timestamp, int n) => throw new NotImplementedException();
    public string? Pay(long timestamp, string accountId, long amount) => throw new NotImplementedException();
    public string? GetPaymentStatus(long timestamp, string accountId, string paymentId) => throw new NotImplementedException();
    public bool MergeAccounts(long timestamp, string accountId1, string accountId2) => throw new NotImplementedException();
    public long? GetBalance(long timestamp, string accountId, long timeAt) => throw new NotImplementedException();
}