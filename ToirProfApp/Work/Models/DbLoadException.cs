namespace Work.Models;

public sealed class DbLoadException : Exception
{
    public DbLoadException(string entityName, Exception innerException)
        : base($"Не удалось загрузить данные: {entityName}", innerException) { }
}
