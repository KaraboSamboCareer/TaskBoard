using System.ComponentModel.DataAnnotations;
using TaskBoard.Enums;
namespace TaskBoard.Models
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        public Status Status { get; set; } = Status.InProgress;
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public DateTime? UpdateAt { get; set; }
        public string? Icon { get; set; }
        public TaskItem() { }
       
        public TaskItem(Guid id, string title, string description)
        {
            Id = id;
            Title = title;
            Description = description;
        }

        public TaskItem(Guid id, string title, string description, Status status, string? icon)
        {
            Id = id;
            Title = title;
            Description = description;
            Status = status;
            Icon = icon;
        }

        public TaskItem(Guid id, string title, string description, Status status)
        {
            Id = id;
            Title = title;
            Description = description;
            Status = status;
        }
    }
}
