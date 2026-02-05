using _0104lab6.Model;

namespace _0104lab6.DataAccess;

public class TariffRepository
{
    private readonly GraphQLClientService _graphql;

    public TariffRepository(GraphQLClientService graphql)
    {
        _graphql = graphql;
    }

    public async Task<List<TariffDto>> GetAllAsync()
    {
        var query = @"
            query {
                tariffs {
                    id
                    apartmentType
                    costPerSquareMeter
                    utilityCostPerPerson
                }
            }";
        return await _graphql.ExecuteQueryReturnListAsync<TariffDto>("tariffs", query);
    }
}