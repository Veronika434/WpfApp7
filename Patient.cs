using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace WpfApp7
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Дата рождения обязательна")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Полис ОМС обязателен")]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "Полис ОМС должен содержать ровно 16 цифр")]
        public string OmsPolicy { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        public string Phone { get; set; }

        public string Diagnosis { get; set; }
    }
    
}
