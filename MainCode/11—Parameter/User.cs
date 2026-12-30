using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public class User
    {
        public enum UserLevelEnum
        {
            NotInit = -1,
            Operator = 0,                 //操作员
            ProcessEngineer = 1,          //工艺工程师
            EquipEngineer = 2,            //设备工程师  
            Manager = 3,                  //管理员
        }
        public static int UserLevel = (int)UserLevelEnum.NotInit;

        public static bool CheckUserIsLogin()
        {
            if (User.UserLevel<=(int)UserLevelEnum.NotInit|| User.UserLevel> (int)UserLevelEnum.Manager)
            {
                return false;
            }
            return true;
        }



    }
}
