using System.Collections;
using System.Collections.Generic;

namespace Data.User
{
    public class UserDataBase
    {
        public static List<UserData> UserList = new();
        public static int SelfUserID = 99999;

        public static void AddUser(UserData userData)
        {
            UserList.Add(userData);
        }

        public static UserData GetUserData(int userID)
        {
            return UserList.Find(u => u.UserID == userID);
        }

        public static UserData GetSelfUserData()
        {
            return GetUserData(SelfUserID);
        }
    }

    public class UserData
    {
        public int UserID;
        public string UserName;
        public int ClubID;
    }
}

