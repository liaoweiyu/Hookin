using System.Collections;
using System.Collections.Generic;
using Data.Club;
using Data.Spot;
using Data.User;
using Newtonsoft.Json;
using UnityEngine;

namespace Data
{
    public class DataBaseCenter
    {
        public static void InitDataBase()
        {
        
        }

        public static void InitUserData()
        {
            var json = PlayerPrefs.GetString("UserDataList", "");
            if (string.IsNullOrEmpty(json))
            {
                UserDataBase.UserList.Add(new UserData()
                {
                    UserID = 99999,
                    UserName = "New account",
                    ClubID = 0,
                });
                
                UserDataBase.UserList.Add(new UserData()
                {
                    UserID = 1,
                    UserName = "Tony",
                    ClubID = 0,
                });
            }
            else
            {
                UserDataBase.UserList = JsonConvert.DeserializeObject<List<UserData>>(json);
            }
        }

        public static void InitSpotData()
        {
            var json = PlayerPrefs.GetString("SpotDataList", "");
            if (string.IsNullOrEmpty(json))
            {
                SpotDataBase.SpotList.Add(new  SpotData()
                {
                    SpotID = 1,
                    Title = "Cook Inlet,Alaska USA",
                    Description = "Surrounded by pristine nature and snow-capped mountains, it is a paradise for salmon and flounder.",
                    OtherInfo = new List<string>()
                    {
                        "salmon, flounder, trout, etc.",
                        "Snow mountain + glacier + bay scenery, polar fishing experience"
                    },
                    Score = 5,
                    PicPath = "ui/spot/Pic1"
                });
                SpotDataBase.SpotList.Add(new  SpotData()
                {
                    SpotID = 2,
                    Title = "Lake Taupo",
                    Description = "Surrounded by pristine nature and snow-capped mountains, it is a paradise for salmon and flounder.",
                    OtherInfo = new List<string>()
                    {
                        "salmon, flounder, trout, etc.",
                        "Snow mountain + glacier + bay scenery, polar fishing experience"
                    },
                    Score = 5,
                    PicPath = "ui/spot/Pic2"
                });
                SpotDataBase.SpotList.Add(new  SpotData()
                {
                    SpotID = 3,
                    Title = "Ari Atoll",
                    Description = "Surrounded by pristine nature and snow-capped mountains, it is a paradise for salmon and flounder.",
                    OtherInfo = new List<string>()
                    {
                        "salmon, flounder, trout, etc.",
                        "Snow mountain + glacier + bay scenery, polar fishing experience"
                    },
                    Score = 5,
                    PicPath = "ui/spot/Pic3"
                });
            }
            else
            {
                SpotDataBase.SpotList = JsonConvert.DeserializeObject<List<SpotData>>(json);
            }
        }

        public void InitClubData()
        {
            var json = PlayerPrefs.GetString("ClubDataList", "");
            if (string.IsNullOrEmpty(json))
            {
                ClubDataBase.ClubList.Add(new ClubData()
                {
                    ClubID = 1,
                    ClubName = "Moonlight Reelers",
                    Description = "Night fishers chasing silver under stars.",
                    Time = "Friday 9:00 PM",
                    Location = "Lakeside Pier",
                    Tips = "You need to bring your own fishing gear",
                    MemberList = new()
                    {
                        
                    }
                });
            }
            else
            {
                ClubDataBase.ClubList =  JsonConvert.DeserializeObject<List<ClubData>>(json);
            }
        }
    }
}

