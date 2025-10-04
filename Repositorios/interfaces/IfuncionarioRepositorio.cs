using CrudF.Models;

namespace CrudF.Repositorios.interfaces
{
    public interface IfuncionarioRepositorio
    {

        Task<List<funcionario>> BuscarTodosUsuarios();

        Task<funcionario> BuscarPorID(int id);
        Task<funcionario> Adicionar(funcionario funcionario);
        Task<funcionario> Atualizar(funcionario funcionario, int id);
        Task<bool> Apagar(int id);
    }
}
