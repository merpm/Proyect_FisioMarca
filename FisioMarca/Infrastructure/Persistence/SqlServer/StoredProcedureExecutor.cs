using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace FisioMarca.Infrastructure.Persistence.SqlServer;

/// <summary>
/// Componente compartido para ejecutar procedimientos almacenados.
/// Los repositorios deciden que SP y parametros utilizar; esta clase
/// administra la conexion, el comando y la lectura de resultados.
/// </summary>
public sealed class StoredProcedureExecutor
{
    private readonly string _connectionString;

    public StoredProcedureExecutor(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("FisioMarcaConnection")
            ?? throw new InvalidOperationException(
                "No se encontro la cadena de conexion 'FisioMarcaConnection'.");
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(
        string procedureName,
        Func<SqlDataReader, T> map,
        IEnumerable<SqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);
        ArgumentNullException.ThrowIfNull(map);

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = 30
        };

        AddParameters(command, parameters);

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var results = new List<T>();
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(map(reader));
        }

        return results;
    }

    public async Task<int> ExecuteAsync(
        string procedureName,
        IEnumerable<SqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = 30
        };

        AddParameters(command, parameters);

        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddParameters(
        SqlCommand command,
        IEnumerable<SqlParameter>? parameters)
    {
        if (parameters is null)
        {
            return;
        }

        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }
    }
}
