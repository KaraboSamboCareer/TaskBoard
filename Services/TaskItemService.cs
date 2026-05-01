using TaskBoard.Enums;
using TaskBoard.Models;
using TaskBoard.Data;

namespace TaskBoard.Services
{
    public class TaskItemService(AppDbContext dbContext)
    {
        //    private List<TaskItem> _tasks = [
        //new TaskItem(id: Guid.NewGuid(), title: "Task in Progress", description: "", status: Status.InProgress, icon: "images/logo.svg"),
        //new TaskItem(id: Guid.NewGuid(), title: "Task Completed", description: "", status: Status.Completed, icon: "images/logo.svg"),
        //new TaskItem(id: Guid.NewGuid(), title: "Task Won't Do", description: "", status: Status.Cancelled, icon: "images/logo.svg"),
        //new TaskItem(id: Guid.NewGuid(), title: "Task To Do", description: "Work on a challenge on devChallenges.io, learn Typescript", status: Status.ToDo, icon: "images/logo.svg"),
        //];

        private AppDbContext db = dbContext;

        public List<TaskItem> GetAll()
        {
            return [.. db.TaskItems];
        }

        public void AddTask(TaskItem taskItem)
        {
            taskItem.Id = Guid.NewGuid();
            db.TaskItems.Add(taskItem);
            db.SaveChanges();
        }

        public TaskItem? GetById(Guid id)
        {
            return db.TaskItems.FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTask(TaskItem updatedTask)
        {
            var existingTask = GetById(updatedTask.Id);
            if (existingTask != null)
            {
                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.Status = updatedTask.Status;
                existingTask.Icon = updatedTask.Icon;
                db.TaskItems.Update(existingTask);
                db.SaveChanges();
            }
        }

        public void DeleteTask(Guid id)
        {
            var taskToRemove = GetById(id);
            if (taskToRemove != null)
            {
                db.TaskItems.Remove(taskToRemove);
                db.SaveChanges();
            }
        }

    }
}
