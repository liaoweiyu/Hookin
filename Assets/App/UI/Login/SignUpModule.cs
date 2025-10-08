using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using App.UI.Common;
using HEDev.UI;
using HEDev.UI.Layer;
using TMPro;
using UnityEngine;

namespace UI.Login
{
    public class SignUpModule : MonoBehaviour
    {
        public TMP_InputField Account;
        public TMP_InputField Password;
        public TMP_InputField Password2;
        public Button SignBtn;
        public Button ProtoBtn;
        public GameObject ProtoCheck;
        
        private const string EmailPattern = 
            @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
        private bool check = false;
        private void Awake()
        {
            SignBtn.AddClick(Login);
            ProtoBtn.AddClick(CheckProto);
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            // 使用Regex进行匹配
            return Regex.IsMatch(email, EmailPattern, RegexOptions.IgnoreCase);
        }

        private void Login()
        {
            if (IsValidEmail(Account.text) == false)
            {
                CommonMessageTip.Create("Email is not valid");
                return;
            }
            
            if (Password.text.Length <= 4)
            {
                CommonMessageTip.Create("Password is too short");
                return;
            }

            if (string.Equals(Password.text, Password2.text) == false)
            {
                CommonMessageTip.Create("Entered passwords differ");
                return;
            }
            
            
        }
        
        private void CheckProto()
        {
            check = !check;
            ProtoCheck.SetActive(check);
        }
    }
}

