using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVM_MGMM.MVVM.Models;
using MVVM_MGMM.MVVM.ViewModels;

namespace MVVM_MGMM.MVVM.ViewModels
{
    internal class PersonViewModel
    {
        public Person Person { get; set; }

        public PersonViewModel()
        {
            Person = new Person
            {
                Name = "Mariana",
                Age = 18,
                Married = true,
                Birthday = new DateTime(2006, 11, 30),
                Weight = 70,
                LunchTime = new TimeSpan(10,4,0)

            };
        }
    }
}
