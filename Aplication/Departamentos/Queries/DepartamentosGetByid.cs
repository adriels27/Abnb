using Domain;

namespace Application.Departamentos.Queries;

public interface IDepartamentoGetByid
{
    Task<DepartamentoGetByidDto?> Execute(int id);
}

public class DepartamentoGetByid : IDepartamentoGetByid
{
    private readonly IDepartamentoRepository _repositoryDepartamento;

    public DepartamentoGetByid(IDepartamentoRepository repositoryDepartamento)
    {
        _repositoryDepartamento = repositoryDepartamento;
    }

    public async Task<DepartamentoGetByidDto?> Execute(int id)
    {
        var departamento = await _repositoryDepartamento.GetByIdAsync(id);
        if (departamento == null) 
        {
            return null;
        }
        
        return new DepartamentoGetByidDto(departamento.Id, departamento.Nombre.Value);
    }
}
public record DepartamentoGetByidDto(int Id, string Nombre);