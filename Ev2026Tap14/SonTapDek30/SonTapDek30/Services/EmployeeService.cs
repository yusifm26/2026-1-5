using SonTapDek30.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SonTapDek30.Services
{
    internal class EmployeeService
    {
        public Employe[] GetAll()
        {
            return new Employe[]
            {
                new Employe { Id = 1, FullName = "Yusif malikov", Age = 19 },
                new Employe { Id = 2, FullName = "Revan Suleymanov", Age = 21 }
            };
        }
    }
}
