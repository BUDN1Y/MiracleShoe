using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleShoe.Models
{
    public class UserData
    {
        public int id { get; set; }
        public string surname { get; set; } = null!;
        public string name { get; set; } = null!;
        public string patronymic { get; set; } = null!;
        public int roleId { get; set; }
        public string roleName { get; set; } = null!;
        public string login { get; set; } = null!;
    }
}
