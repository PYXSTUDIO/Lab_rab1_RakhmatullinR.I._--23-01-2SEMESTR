using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.Helper
{
    public class FindRole
    {
        private int _id;

        public FindRole(int id)
        {
            this._id = id;
        }

        public bool RolePredicate(Role role)
        {
            return role.Id == _id;
        }
    }
}