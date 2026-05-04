using System;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model
{
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Birthday { get; set; }   

        public Person() { }

        public Person CopyFromPersonDPO(PersonDPO personDpo)
        {
            var vmRole = RoleViewModel.Instance;
            int roleId = 0;
            foreach (var r in vmRole.ListRole)
            {
                if (r.NameRole == personDpo.Role)
                {
                    roleId = r.Id;
                    break;
                }
            }
            return new Person
            {
                Id = personDpo.Id,
                RoleId = roleId,
                FirstName = personDpo.FirstName,
                LastName = personDpo.LastName,
                Birthday = personDpo.Birthday
            };
        }
    }
}