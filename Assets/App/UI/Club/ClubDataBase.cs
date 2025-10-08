using System.Collections;
using System.Collections.Generic;
using System.Linq;
using App.UI.Common;
using Data.User;

namespace Data.Club
{
    public class ClubDataBase
    {
        public static List<ClubData> ClubList = new();

        public static void AddClub(ClubData club)
        {
            ClubList.Add(club);
        }

        public static ClubData GetClubData(int clubID)
        {
            return ClubList.Select(c => c).FirstOrDefault(c => c.ClubID == clubID);
        }

        public static void JoinClub(int id)
        {
            var selfUserData = UserDataBase.GetSelfUserData();
            if (selfUserData.ClubID >= 0)
            {
                CommonMessageTip.Create("You have joined the club");
                return;
            }

            selfUserData.ClubID = id;
            //send event
        }
    }

    public class ClubData
    {
        public int ClubID;
        public int UserID;
        public string ClubName;
        public string Description;
        public string Time;
        public string Location;
        public string Tips;
        public List<int> MemberList = new();
    }
    
}

