using SegurosVida.Domain.Entities;

namespace SegurosVida.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

public interface IPersonaRepository : IRepository<Persona>
{
    Task<Persona?> GetByIdentificacionAsync(string identificacion);
    Task<IEnumerable<Persona>> SearchAsync(string? nombre, bool? estado, int? edadMin, int? edadMax);
    Task<bool> ExisteIdentificacionAsync(string identificacion, int? excludeId = null);
}

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByUsernameAsync(string username);
}