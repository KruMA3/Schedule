namespace ScheduleGenerator.Models
{

    /// <summary>
    /// Определяет вид учебного занятия.
    /// </summary>
    public enum LessonType
    {
        /// <summary>
        /// Лекционное занятие.
        /// </summary>
        Lecture,

        /// <summary>
        /// Практическое занятие.
        /// </summary>
        Practice,

        /// <summary>
        /// Курсовая работа.
        /// </summary>
        Course
    }

    /// <summary>
    /// Определяет часть учебной группы,
    /// для которой проводится занятие.
    /// </summary>
    public enum GroupPart
    {
        /// <summary>
        /// Занятие проводится для всей группы.
        /// </summary>
        WholeGroup,

        /// <summary>
        /// Занятие проводится для первой подгруппы.
        /// </summary>
        FirstSubgroup,

        /// <summary>
        /// Занятие проводится для второй подгруппы.
        /// </summary>
        SecondSubgroup
    }
}