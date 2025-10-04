using CrudF.Data;
using CrudF.Models;
using CrudF.Repositorios.interfaces;
using Microsoft.EntityFrameworkCore;

namespace CrudF.Repositorios
{
    public class FuncionarioRepositorio : IfuncionarioRepositorio
    {
        private readonly FuncionariosDBContext _dbContext;

        public FuncionarioRepositorio(FuncionariosDBContext funcionariosDB)
        {
            _dbContext = funcionariosDB;

        }
        public async Task<funcionario> BuscarPorID(int id)
        {
            return await _dbContext.funcionarios.FirstOrDefaultAsync(x => x.Id == id);
        }

      public async  Task<List<funcionario>> BuscarTodosUsuarios()
        {
            return await _dbContext.funcionarios.ToListAsync();
        }
       public async Task<funcionario> Adicionar(funcionario funcionario)
        {
          await _dbContext.funcionarios.AddAsync(funcionario);
          await  _dbContext.SaveChangesAsync();
            return funcionario;

        }

        public async Task<funcionario> Atualizar(funcionario funcionario, int id)
        {

           funcionario funcionarioPorID = await BuscarPorID(id);

            if(funcionarioPorID == null)
            {
                throw new Exception($"Funcionario para o ID: {id} nao foi encontrado");

            }
            funcionarioPorID.nome = funcionario.nome;
            funcionarioPorID.cargo = funcionario.cargo;
            funcionarioPorID.departamento = funcionario.departamento;
            funcionarioPorID.salario = funcionario.salario;

            _dbContext.funcionarios.Update(funcionarioPorID);
            await _dbContext.SaveChangesAsync();

            return funcionarioPorID;


        }


       public async Task<bool> Apagar(int id)
        {


            funcionario funcionarioPorID = await BuscarPorID(id);

            if (funcionarioPorID == null)
            {
                throw new Exception($"Funcionario para o ID: {id} nao foi encontrado");

            }
            

            _dbContext.funcionarios.Remove(funcionarioPorID);
           await _dbContext.SaveChangesAsync();

            return true;


        }

    }

       

    }
}
