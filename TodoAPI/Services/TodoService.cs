using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoAPI.Data;
using TodoAPI.Dtos;
using TodoAPI.Models;

namespace TodoAPI.Services
{
    public class TodoService(AppDbContext context) : ITodoService
    {
        public async Task<TodoResponse> CreateTodoAsync(CreateTodoRequest todo)
        {
            //create new todo item
            var newTodo = new Todo
            {
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = false
            };

            //get db context to add the new item and save changes
            context.Todos.Add(newTodo);
            await context.SaveChangesAsync();

            //return the created todo item as a response dto
            return new TodoResponse
            {
                Id = newTodo.Id,
                Title = newTodo.Title??"",
                Description = newTodo.Description,
                IsCompleted = newTodo.IsCompleted
            };
        }

        public async Task<bool> DeleteTodoAsync(int id)
        {
            // find the todo item by id
            var todo = await context.Todos.FindAsync(id);

            //return false if not found
            if (todo == null)
            {
                return false;
            }

            //remove the todo item and save changes
            context.Todos.Remove(todo);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<List<TodoResponse>> GetAllTodosAsync()
        {
            // get all todo items from the database
            // map them to response dto and return as a list
            var todos = await context.Todos.Select(t => new TodoResponse
            {
                Id = t.Id,
                Title = t.Title??"",
                Description = t.Description,
                IsCompleted = t.IsCompleted
            }).ToListAsync();

            //return empty list if no todos found
            if (todos == null || todos.Count == 0)
            {
                return new List<TodoResponse>();
            }

            return todos;
        }

        public async Task<TodoResponse?> GetTodoByIdAsync(int id)
        {

            //find the todo item by id
            var todo = await context.Todos.FindAsync(id);

            //return null if not found
            if (todo == null)
            {
                return null;
            }

            // map the todo item to response dto and return
            return new TodoResponse
            {
                Id = todo.Id,
                Title = todo.Title??"",
                Description = todo.Description,
                IsCompleted = todo.IsCompleted
            };
        }

        public async Task<TodoResponse?> UpdateTodoAsync(int id, UpdateTodoRequest todo)
        {
            //find the existing todo item by id
            var existingTodo =  await context.Todos.FindAsync(id);

            //return null if not found
            if (todo == null || existingTodo == null)
            {
                return null;
            }

            //update the todo item properties
            existingTodo.Title = todo.Title ?? existingTodo.Title;
            existingTodo.Description = todo.Description ?? existingTodo.Description;
            existingTodo.IsCompleted = todo.IsCompleted;

            //save changes to the database
            await context.SaveChangesAsync();

            //map the updated todo item to response dto and return
            return new TodoResponse
            {
                Id = existingTodo.Id,
                Title = existingTodo.Title??"",
                Description = existingTodo.Description,
                IsCompleted = existingTodo.IsCompleted
            };
        }
    }
}
