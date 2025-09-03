using App.LoadingFunction;
using HEDev.UI.Layer;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using System.Text.RegularExpressions;

namespace App.UI.Login
{
    public class LoginLayer : LayerContent
    {
        [SerializeField] private GameObject _signNode;
        [SerializeField] private TMP_InputField _emailInput;
        [SerializeField] private TMP_InputField _passwordsInput;
        [SerializeField] private GameObject _selectNode;

        private bool _select = false;

        private const string EmailPattern = 
        @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            // 使用Regex进行匹配
            return Regex.IsMatch(email, EmailPattern, RegexOptions.IgnoreCase);
        }

        private void Awake()
        {
            _selectNode.SetActive(_select);
        }

        public void OnClickSignup()
        {
            _signNode.SetActive(true);
        }

        public void OnClickSelect()
        {
            _select = !_select;
            _selectNode.SetActive(_select);
        }

        public void OnClickBack()
        {
            _signNode.SetActive(false);
        }

        public void OnClickConfirm()
        {
            if (_select == false)
            {
                return;
            }

            if (_passwordsInput.text.Length <= 4)
            {
                return;
            }

            if (IsValidEmail(_emailInput.text) == false)
            {
                return;
            }
        }

    }
}
