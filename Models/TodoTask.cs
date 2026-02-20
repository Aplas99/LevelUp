namespace LevelUp.Models;

/*
    This file will need:
    - Variable to house a task
    - The current task model consists of an Id, Title, Descrption,
    DueDate, Status, CreatedAt, UpdatedAt, CompletedAt, FailedAt, Stat

    Statuses:
    Strength → workouts per week

    Agility → skill learning & adaptability

    Vitality → sleep, diet, energy metrics

    Intelligence → study hours & skill acquisition

    Perception → journaling, reflection, social awareness

    Luck → networking & attempts made

    Charisma → Your ability to influence, connect with, and inspire others
*/

public enum TaskStatus
{
    Pending,
    Completed,
    Failed
}

public enum TaskAttribute
{
    None,
    Strength,
    Agility,
    Vitality,
    Intelligence,
    Perception,
    Charisma,
    Luck
}

public class TodoTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Pending;
    public TaskAttribute SkillAttribute { get; set; } = TaskAttribute.None;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public DateTime? FailedAt { get; set; }
}