using SonTapDek30.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SonTapDek30.Services
{
    internal class TeacherService
    {
        public Teacher[] GetAll()
        {
            return new Teacher[]
            {
                new Teacher { Id = 1, Name = "Murat", Salary = 1500, Age = 35 },
                new Teacher { Id = 2, Name = "Polat", Salary = 1800, Age = 40 }
            };
        }
    }
}
