using System.Windows;

namespace WPF.Services
{
    /// <summary>
    /// Единое подтверждение действий («Вы уверены, что…?»).
    /// </summary>
    public static class ConfirmDialog
    {
        public static bool Yes(string message, string title = "Подтверждение")
            => MessageBox.Show(message, title,
                   MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        public static bool Delete(string what, string title = "Удаление")
            => Yes($"Вы уверены, что хотите удалить {what}?", title);

        public static bool Add(string what, string title = "Добавление")
            => Yes($"Вы уверены, что хотите добавить {what}?", title);

        public static bool Save(string what, string title = "Сохранение")
            => Yes($"Вы уверены, что хотите сохранить {what}?", title);

        public static bool Generate(string period, string title = "Автогенерация")
            => Yes($"Вы уверены, что хотите сгенерировать расписание на период {period}?\n" +
                   "Текущие строки будут заменены.", title);
    }
}