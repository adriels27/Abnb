using Domain;

namespace Infrastructure.Data.Repository;

public class DepartamentoRepository : IDepartamentoRepository
{
    public Task AddAsync(Departamento departamento)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Departamento>> GetAllAsync()
    {
        return await Task.FromResult(
            new List<Departamento>
            {
                new Departamento { Id = 1, Nombre = "Departamento de TI" },
                new Departamento { Id = 2, Nombre = "Departamento de RH" },
                new Departamento { Id = 3, Nombre = "Departamento de Marketing" }
            });
    }

    public Task<Departamento?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Departamento departamento)
    {
        throw new NotImplementedException();
    }
}