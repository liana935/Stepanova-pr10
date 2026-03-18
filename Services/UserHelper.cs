using ComputerCompany.Models;
using System;

namespace ComputerCompany.Services
{
    public static class UserHelper
    {
        public static string GetTimeOfDayGreeting()
        {
            int hour = DateTime.Now.Hour;

            if (hour >= 10 && hour <= 12)
                return "Доброе утро";
            else if (hour >= 12 && hour <= 17)
                return "Добрый день";
            else if (hour >= 17 && hour <= 19)
                return "Добрый вечер";
            else
                return "Здравствуйте";
        }
        public static string GetFullUserName(users user)
        {
            if (user == null) return "Гость";

            // Для сотрудников
            if (user.id_employees.HasValue && user.employees != null)
            {
                string firstName = user.employees.first_name ?? "";
                string lastName = user.employees.last_name ?? "";

                // В таблице employees нет поля middle_name, поэтому используем только имя и фамилию
                return $"{lastName} {firstName}".Trim();
            }
            // Для клиентов
            else if (user.id_clients.HasValue && user.clients != null)
            {
                string firstName = user.clients.first_name ?? "";
                string lastName = user.clients.last_name ?? "";

                // В таблице clients нет поля middle_name, поэтому используем только имя и фамилию
                return $"{lastName} {firstName}".Trim();
            }

            return user.login ?? "Пользователь";
        }
        public static bool IsWorkingTime()
        {
            int hour = DateTime.Now.Hour;
            return hour >= 10 && hour < 19;
        }
        public static bool CheckEmployeeAccess(users user)
        {
            // Если это не сотрудник (клиент), то доступ всегда разрешен
            if (user.role?.ToLower() == "user")
                return true;

            // Для сотрудников проверяем рабочее время
            return IsWorkingTime();
        }
        public static string GetNotWorkingTimeMessage()
        {
            return $"В настоящее время ({DateTime.Now:HH:mm}) доступ к системе для сотрудников закрыт.\n" +
                   $"Рабочее время: с 10:00 до 19:00.\n\n" +
                   $"Пожалуйста, авторизуйтесь в рабочее время.";
        }
    }
}