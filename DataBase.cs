using SQLite;
using TarefasApp.Models;

//Julia Lemos

namespace TarefasApp.Services
{
    public class DataBase
    {
        // Conexão com o banco de dados
        private SQLiteAsyncConnection _database;

        public DataBase()
        {
            // Inicializa a conexão
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "Tarefas.db3");
            _database = new SQLiteAsyncConnection(databasePath);

            // Cria a tabela de Tarefas, se ela não existir
            _database.CreateTableAsync<Tarefa>().Wait();
        }

        // Recupera todas as tarefas
        public async Task<List<Tarefa>> GetTarefasAsync()
        {
            return await _database.Table<Tarefa>().ToListAsync();
        }

        // Salva ou atualiza uma tarefa
        public async Task<int> SaveTarefaAsync(Tarefa tarefa)
        {
            if (tarefa.Id != 0)
            {
                // Atualiza uma tarefa existente
                return await _database.UpdateAsync(tarefa);
            }
            else
            {
                // Insere uma nova tarefa
                return await _database.InsertAsync(tarefa);
            }
        }

        // Deleta uma tarefa
        public async Task<int> DeleteTarefaAsync(Tarefa tarefa)
        {
            return await _database.DeleteAsync(tarefa);
        }
    }
}