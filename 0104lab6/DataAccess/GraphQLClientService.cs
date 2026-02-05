using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.SystemTextJson;
using System.Text.Json;

namespace _0104lab6.DataAccess;

public class GraphQLClientService
{
    private readonly GraphQLHttpClient _client;

    public GraphQLClientService()
    {
        _client = new GraphQLHttpClient("https://localhost:7068/graphql", new SystemTextJsonSerializer());
    }

    public async Task<List<T>> ExecuteQueryReturnListAsync<T>(string graphQLQueryType, string query)
    {
        var request = new GraphQLRequest { Query = query };
        var response = await _client.SendQueryAsync<JsonElement>(request);
        var array = response.Data.GetProperty(graphQLQueryType).EnumerateArray();
        return array.Select(item => JsonSerializer.Deserialize<T>(item.ToString())!).ToList();
    }

    public async Task<T> ExecuteMutationAsync<T>(string graphQLQueryType, string query)
    {
        var request = new GraphQLRequest { Query = query };
        var response = await _client.SendMutationAsync<JsonElement>(request);
        var data = response.Data.GetProperty(graphQLQueryType);
        return JsonSerializer.Deserialize<T>(data.ToString())!;
    }
}