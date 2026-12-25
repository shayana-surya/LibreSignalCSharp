namespace LibreSignal.CSharp;

/// <summary>API contract for the in-memory-database tests; challenge behavior is intentionally unimplemented.</summary>
public sealed class InMemoryDatabase
{
    public string Set(string key, string field, string value) => throw new NotImplementedException();
    public string Get(string key, string field) => throw new NotImplementedException();
    public string Delete(string key, string field) => throw new NotImplementedException();
    public string Scan(string key) => throw new NotImplementedException();
    public string ScanByPrefix(string key, string prefix) => throw new NotImplementedException();
    public string SetAt(string key, string field, string value, long timestamp) => throw new NotImplementedException();
    public string SetAtWithTtl(string key, string field, string value, long timestamp, long ttl) => throw new NotImplementedException();
    public string DeleteAt(string key, string field, long timestamp) => throw new NotImplementedException();
    public string GetAt(string key, string field, long timestamp) => throw new NotImplementedException();
    public string ScanAt(string key, long timestamp) => throw new NotImplementedException();
    public string ScanByPrefixAt(string key, string prefix, long timestamp) => throw new NotImplementedException();
    public string Backup(long timestamp) => throw new NotImplementedException();
    public string Restore(long timestamp, long timestampToRestore) => throw new NotImplementedException();
}