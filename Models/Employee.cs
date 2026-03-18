using System.ComponentModel.DataAnnotations;

namespace ComputerCompany.Models
{
    public class Employee
    {
        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 50 символов")]
        public string first_name { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна быть от 2 до 50 символов")]
        public string last_name { get; set; }

        [Required(ErrorMessage = "Логин обязателен")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 50 символов")]
        public string login { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(255, MinimumLength = 4, ErrorMessage = "Пароль должен быть от 4 символов")]
        public string password { get; set; }

        [Required(ErrorMessage = "Должность обязательна")]
        [StringLength(50, ErrorMessage = "Должность не может быть длиннее 50 символов")]
        public string position { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [StringLength(50, ErrorMessage = "Телефон не может быть длиннее 50 символов")]
        public string phone { get; set; }
    }

    [MetadataType(typeof(Employee))]
    public partial class employees
    {
        
    }
}