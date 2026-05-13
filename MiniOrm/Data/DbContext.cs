using Npgsql;
public abstract class DbContext
{
    protected readonly string ConnectionString;
    protected DbContext(string connStr)
    {
        ConnectionString = connStr;
        InitializeSets();
    }
    // Creates a DbSet bound to this context's connection string.
    protected DbSet<T> Set<T>() where T : new() => new(ConnectionString);
    // Opens and immediately disposes a connection to verify credentials.
    public void TestConnection()
    {
        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        Console.WriteLine("Connection OK.");
    }
    // Scans derived class properties of type DbSet<T> and initialises them via reflection.
    private void InitializeSets()
    {
        var setType = typeof(DbSet<>);
        foreach (var prop in GetType().GetProperties())
        {
            if (!prop.PropertyType.IsGenericType) continue;
            if (prop.PropertyType.GetGenericTypeDefinition() != setType) continue;

            var entityType = prop.PropertyType.GetGenericArguments()[0];
            var instance = Activator.CreateInstance(prop.PropertyType, ConnectionString)!;
            prop.SetValue(this, instance);
        }
    }
}