using _0104lab6.Model;

namespace _0104lab6.DataAccess;

public class TenantRepository
{
    private readonly GraphQLClientService _graphql;

    public TenantRepository(GraphQLClientService graphql)
    {
        _graphql = graphql;
    }

    public async Task<List<TenantDto>> GetAllAsync()
    {
        var query = @"
            query {
                tenants {
                    id
                    fullName
                    residentsCount
                    livingArea
                    apartmentType
                    debt
                    tariffId
                }
            }";
        return await _graphql.ExecuteQueryReturnListAsync<TenantDto>("tenants", query);
    }

    public async Task<TenantDto> CreateAsync(CreateTenantModel model)
    {
        var query = $@"
            mutation {{
                addTenant(tenant: {{
                    fullName: ""{model.FullName.Replace("\"", "\\\"")}"",
                    residentsCount: {model.ResidentsCount},
                    livingArea: {model.LivingArea},
                    apartmentType: ""{model.ApartmentType.Replace("\"", "\\\"")}"",
                    tariffId: {model.TariffId}
                }}) {{
                    id
                    fullName
                    residentsCount
                    livingArea
                    apartmentType
                    debt
                    tariffId
                }}
            }}";
        return await _graphql.ExecuteMutationAsync<TenantDto>("addTenant", query);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var query = $@"
            mutation {{
                deleteTenant(id: {id})
            }}";
        try
        {
            await _graphql.ExecuteMutationAsync<object>("deleteTenant", query);
            return true;
        }
        catch
        {
            return false;
        }
    }
}