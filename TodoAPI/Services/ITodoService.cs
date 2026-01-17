using TodoAPI.Dtos;

namespace TodoAPI.Services
{
    public interface ITodoService
    {
        Task<List<TodoResponse>> GetAllTodosAsync();
        Task<TodoResponse?> GetTodoByIdAsync(int id);
        Task<TodoResponse> CreateTodoAsync(CreateTodoRequest todo);
        Task<TodoResponse?> UpdateTodoAsync(int id, UpdateTodoRequest todo);
        Task<bool> DeleteTodoAsync(int id);
    }
}
