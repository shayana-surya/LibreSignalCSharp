using LibreSignal.CSharp;
using Xunit;

namespace LibreSignal.CSharp.Tests;

public sealed class InMemoryDatabaseTests
{
    [Fact]
    public void SetAndGet_StoresMultipleFields()
    {
        var db = new InMemoryDatabase();
        Assert.Equal("", db.Set("user1", "name", "Alice"));
        Assert.Equal("", db.Set("user1", "age", "30"));
        Assert.Equal("Alice", db.Get("user1", "name"));
        Assert.Equal("30", db.Get("user1", "age"));
    }

    [Fact]
    public void Set_OverwritesExistingField()
    {
        var db = new InMemoryDatabase();
        db.Set("user1", "name", "Alice");
        db.Set("user1", "name", "Bob");
        Assert.Equal("Bob", db.Get("user1", "name"));
    }

    [Fact]
    public void Get_ReturnsEmptyForMissingKeyOrField()
    {
        var db = new InMemoryDatabase();
        Assert.Equal("", db.Get("user1", "field"));
        db.Set("user1", "name", "Alice");
        Assert.Equal("", db.Get("user1", "non_existent"));
    }

    [Fact]
    public void Delete_ReturnsWhetherFieldWasRemoved()
    {
        var db = new InMemoryDatabase();
        db.Set("user1", "name", "Alice");
        Assert.Equal("true", db.Delete("user1", "name"));
        Assert.Equal("", db.Get("user1", "name"));
        Assert.Equal("false", db.Delete("user1", "name"));
        Assert.Equal("false", db.Delete("non_existent", "field"));
    }

    [Fact]
    public void Scan_SortsFieldsLexicographically()
    {
        var db = new InMemoryDatabase();
        db.Set("user1", "name", "Alice");
        db.Set("user1", "age", "30");
        db.Set("user1", "city", "NY");
        db.Set("user1", "abc", "123");
        Assert.Equal("abc(123), age(30), city(NY), name(Alice)", db.Scan("user1"));
        Assert.Equal("", db.Scan("non_existent"));
    }

    [Fact]
    public void ScanByPrefix_ReturnsOnlyMatchingFields()
    {
        var db = new InMemoryDatabase();
        db.Set("user1", "name", "Alice");
        db.Set("user1", "age", "30");
        db.Set("user1", "city", "NY");
        db.Set("user1", "abc", "123");
        Assert.Equal("abc(123), age(30)", db.ScanByPrefix("user1", "a"));
        Assert.Equal("name(Alice)", db.ScanByPrefix("user1", "n"));
        Assert.Equal("", db.ScanByPrefix("user1", "xyz"));
    }

    [Fact]
    public void SetAtAndGetAt_ReadsTimestampedValues()
    {
        var db = new InMemoryDatabase();
        Assert.Equal("", db.SetAt("user1", "name", "Alice", 100));
        Assert.Equal("", db.SetAt("user1", "age", "30", 101));
        Assert.Equal("Alice", db.GetAt("user1", "name", 102));
        Assert.Equal("30", db.GetAt("user1", "age", 103));
    }

    [Fact]
    public void GetAt_ReturnsEmptyForMissingFields()
    {
        var db = new InMemoryDatabase();
        Assert.Equal("", db.GetAt("user2", "name", 100));
        Assert.Equal("", db.GetAt("user1", "non_existent", 101));
    }

    [Fact]
    public void SetAtWithTtl_ExpiresAtEndOfHalfOpenInterval()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("user1", "name", "Alice", 100, 10);
        Assert.Equal("Alice", db.GetAt("user1", "name", 105));
        Assert.Equal("", db.GetAt("user1", "name", 110));
        Assert.Equal("", db.GetAt("user1", "name", 115));
    }

    [Fact]
    public void SetAt_OverwriteRemovesPreviousTtl()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("user1", "name", "Alice", 100, 10);
        db.SetAt("user1", "name", "Bob", 105);
        Assert.Equal("Bob", db.GetAt("user1", "name", 110));
        Assert.Equal("Bob", db.GetAt("user1", "name", 140));
    }

    [Fact]
    public void SetAtWithTtl_OverwriteResetsTtl()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("user1", "name", "Alice", 100, 10);
        Assert.Equal("Alice", db.GetAt("user1", "name", 105));
        db.SetAtWithTtl("user1", "name", "Bob", 106, 10);
        Assert.Equal("Bob", db.GetAt("user1", "name", 110));
        Assert.Equal("", db.GetAt("user1", "name", 117));
    }

    [Fact]
    public void NonTimestampedGetAndScans_IgnoreTtl()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("user1", "name", "Alice", 100, 10);
        db.SetAtWithTtl("user1", "age", "30", 101, 5);
        db.SetAtWithTtl("user1", "city", "NY", 102, 15);
        db.SetAtWithTtl("user1", "nationality", "free_country", 103, 5);
        Assert.Equal("Alice", db.Get("user1", "name"));
        Assert.Equal("age(30), city(NY), name(Alice), nationality(free_country)", db.Scan("user1"));
        Assert.Equal("age(30)", db.ScanByPrefix("user1", "a"));
        Assert.Equal("name(Alice), nationality(free_country)", db.ScanByPrefix("user1", "n"));
    }

    [Fact]
    public void ScanAt_FiltersExpiredFields()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("user1", "name", "Alice", 100, 10);
        db.SetAtWithTtl("user1", "age", "30", 101, 5);
        db.SetAtWithTtl("user1", "city", "NY", 102, 15);
        Assert.Equal("age(30), city(NY), name(Alice)", db.ScanAt("user1", 105));
        Assert.Equal("city(NY), name(Alice)", db.ScanAt("user1", 106));
        Assert.Equal("city(NY)", db.ScanAt("user1", 110));
        Assert.Equal("city(NY)", db.ScanAt("user1", 116));
        Assert.Equal("", db.ScanAt("user1", 117));
    }

    [Fact]
    public void DeleteAt_ReturnsFalseForExpiredField()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("key", "field", "value", 1, 5);
        Assert.Equal("false", db.DeleteAt("key", "field", 6));
        Assert.Equal("true", db.DeleteAt("key", "field", 5));
    }

    [Fact]
    public void ScanByPrefixAt_FiltersByPrefixAndExpiration()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("user1", "name", "Alice", 100, 10);
        db.SetAtWithTtl("user1", "age", "30", 101, 5);
        db.SetAtWithTtl("user1", "city", "NY", 102, 15);
        db.SetAtWithTtl("user1", "nationality", "free_country", 103, 5);
        Assert.Equal("age(30)", db.ScanByPrefixAt("user1", "a", 105));
        Assert.Equal("", db.ScanByPrefixAt("user1", "a", 106));
        Assert.Equal("name(Alice), nationality(free_country)", db.ScanByPrefixAt("user1", "n", 107));
        Assert.Equal("name(Alice)", db.ScanByPrefixAt("user1", "n", 109));
    }

    [Fact]
    public void Backup_ReturnsNumberOfLiveRecords()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("A", "B", "C", 1, 10);
        Assert.Equal("1", db.Backup(3));
        Assert.Equal("0", db.Backup(12));
    }

    [Fact]
    public void Restore_UsesLatestBackupAtOrBeforeRequestedTimeAndPreservesRemainingTtl()
    {
        var db = new InMemoryDatabase();
        db.SetAtWithTtl("A", "B", "C", 1, 10);
        db.Backup(3);
        db.SetAt("A", "D", "E", 4);
        db.Backup(5);
        db.DeleteAt("A", "B", 8);
        db.Backup(9);
        Assert.Equal("", db.Restore(10, 7));
        db.Set("B", "C", "D");
        Assert.Equal("B(C), D(E)", db.ScanAt("A", 15));
        Assert.Equal("D(E)", db.ScanAt("A", 16));
        Assert.Equal("C(D)", db.ScanAt("B", 17));
    }
}