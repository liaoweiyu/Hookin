using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using HEDev.Singleton;
using Newtonsoft.Json;
using HEDev.EventSystem;
using Newtonsoft.Json.Linq;
using UniRx;
using UnityEngine.Networking;
using UnityEngine.UI;
using App.IosFunction;

public class UserDataManger : MonoSingleton<UserDataManger>, IEventSender
{
    EventDispatcher IEventSender.Dispatcher => EventDispatcher.Global;

    protected override void Init()
    {
        LoadSelfCoinCount();
        LoadCallUserData();
        LoadSelfUserData();
        LoadBlogDataList();
        LoadUserChatDataList();
        LoadArticleDataList();
    }

    private List<UserData> _userDataList = new();
    public List<UserData> GetUserDataList() => _userDataList;

    private UserData _selfUserData = null;
    public UserData GetSelfUserData() => _selfUserData;

    private List<BlogData> _blogDataList = new();
    public List<BlogData> GetBlogDataList() => _blogDataList;

    private List<UserChatData> _userChatDataList = new();
    public List<UserChatData> GetUserChatDataList() => _userChatDataList;
    public UserChatData GetUserChatDataByID(int id) => _userChatDataList.Find(x => x.UserID == id);

    private List<ArticleData> _articleDataList = new();
    public List<ArticleData> GetArticleDataList() => _articleDataList;

    private int _coinCount;
    public int GetCoinCount() => _coinCount;

    public void ClearAccountData()
    {
        _userDataList = new();
        _selfUserData = null;
        _blogDataList = new();
        _userChatDataList = new();
        _articleDataList = new();
        _coinCount = 0;
        Init();
    }

    private void LoadSelfCoinCount()
    {
        _coinCount = PlayerPrefs.GetInt("CoinCount", 0);
    }

    private void SaveSelfCoinCount()
    {
        PlayerPrefs.SetInt("CoinCount", _coinCount);
        this.DispatchEvent(Witness<OnCoinCountUpdatedEvent>._);
    }

    public void AddCoinCount(int count)
    {
        _coinCount += count;
        SaveSelfCoinCount();
    }

    public void ConsumeCoinCount(int count)
    {
        _coinCount -= count;
        SaveSelfCoinCount();
    }

    private void LoadCallUserData()
    {
        var json = PlayerPrefs.GetString("UserDataList", "");
        if (string.IsNullOrEmpty(json))
        {
            LoadDefaultUserDataList();
            return;
        }

        // 反序列化
        List<UserData> dataList = JsonConvert.DeserializeObject<List<UserData>>(json);
        _userDataList = dataList;
    }

    private void LoadSelfUserData()
    {
        var json = PlayerPrefs.GetString("SelfUserData", "");
        if (string.IsNullOrEmpty(json))
        {
            _selfUserData = new UserData()
            {
                ID = 9999999,
                Name = "New Player",
                HeadIcon = "ui/login/HeadDef",
                CharPic = "",
                Cared = true,
                Introduction = ""
            };
            return;
        }

        // 反序列化
        _selfUserData = JsonConvert.DeserializeObject<UserData>(json);
    }

    private void LoadBlogDataList()
    {
        var json = PlayerPrefs.GetString("BlogDataList", "");
        if (string.IsNullOrEmpty(json))
        {
            LoadDefaultBlogDataList();
            return;
        }

        // 反序列化
        List<BlogData> dataList = JsonConvert.DeserializeObject<List<BlogData>>(json);
        _blogDataList = dataList;
    }

    private void LoadArticleDataList()
    {
        var json = PlayerPrefs.GetString("ArticleDataList", "");
        if (string.IsNullOrEmpty(json))
        {
            LoadDefaultArticleDataList();
            return;
        }

        List<ArticleData> dataList = JsonConvert.DeserializeObject<List<ArticleData>>(json);
        _articleDataList = dataList;
    }

    private void LoadDefaultArticleDataList()
    {
        _articleDataList.Clear();
        _articleDataList.Add(new ArticleData()
        {
            Title = "The All England Lawn Tennis Club",
            ArticlePic = "ui/article/Article1",
            Content =
                "The All England Lawn Tennis Club is located in London, England. It is one of the oldest and most prestigious tennis venues in the world and the venue for the Wimbledon Tennis Championships. Founded in 1868, it is famous for its traditional grass courts, and the tradition that players must wear white clothes on the court is still preserved. Every summer, the world's top players gather here to compete for honors on the solemn center court. The royal box, strawberry cream and green stands together create a unique classic and noble atmosphere of Wimbledon.",
            Score = 50,
        });
        _articleDataList.Add(new ArticleData()
        {
            Title = "The Art of Finding Stillness in Nature’s Embrace",
            ArticlePic = "ui/article/Artical2",
            Content =
                "In the quiet corners of our bustling lives, moments of pure tranquility often feel like distant dreams. Yet, sometimes, all it takes is a single image to remind us that peace is never far—it simply waits, patiently, in the folds of nature’s gentle hands.\nThe photograph captures a scene that feels almost suspended in time. A narrow, weathered wooden dock stretches into a mirror-smooth lake, its planks softened by years of sun and rain. The water, a flawless expanse of silver and pale gold, reflects the sky with such clarity that it becomes impossible to tell where the heavens end and the earth begins. Wisps of mist linger above the surface like whispered secrets, while distant hills fade into a watercolor hush of lavender and sage. There is no wind, no ripple—only the quiet breathing of the world.\nWhat strikes me most is the absence of human presence. No footprints mar the dock’s dusty path; no oar disturbs the lake’s glassy skin. This is nature unbothered, a canvas untouched by hurry or noise. It invites us not to conquer, but to listen. To sit. To let the stillness seep into our bones until the chaos we carry begins to dissolve.",
            Score = 48,
        });
    }

    private void SaveArticleDataList()
    {
        string json = JsonConvert.SerializeObject(_articleDataList, Formatting.Indented);
        PlayerPrefs.SetString("ArticleDataList", json);
    }

    private void LoadUserChatDataList()
    {
        var json = PlayerPrefs.GetString("UserChatDataList", "");
        if (string.IsNullOrEmpty(json))
        {
            return;
        }

        // 反序列化
        List<UserChatData> dataList = JsonConvert.DeserializeObject<List<UserChatData>>(json);
        _userChatDataList = dataList;
    }

    private void LoadDefaultUserDataList()
    {
        _userDataList.Clear();
        _userDataList.Add(new UserData()
        {
            ID = 1,
            Name = "Nick",
            HeadIcon = "ui/call/Head1",
            CharPic = "ui/call/Picture1",
            Video = "Video1",
            Follower = 178,
            Following = 10,
            Introduction = "Tennis obsessed. Sharing the love, the rallies, and everything in between.",
            Cared = false,
        });
        _userDataList.Add(new UserData()
        {
            ID = 2,
            Name = "Mage",
            HeadIcon = "ui/call/Head2",
            CharPic = "ui/call/Picture2",
            Video = "Video2",
            Follower = 354,
            Following = 2,
            Introduction = "Your go-to for tennis passion, pro insights & gear reviews. Let's talk tennis!",
            Cared = true,
        });
        _userDataList.Add(new UserData()
        {
            ID = 3,
            Name = "Tony",
            HeadIcon = "ui/call/Head3",
            CharPic = "ui/call/Picture3",
            Video = "Video3",
            Follower = 123,
            Following = 98,
            Introduction = "Living for baseline battles & net play. Documenting my tennis journey. Join me!",
            Cared = true,
        });
        _userDataList.Add(new UserData()
        {
            ID = 4,
            Name = "Terry",
            HeadIcon = "ui/call/Head4",
            CharPic = "ui/call/Picture4",
            Video = "Video4",
            Follower = 453,
            Following = 29,
            Introduction = "Tennis coach & content creator. Breaking down the game to help you level up.",
            Cared = true,
        });
        _userDataList.Add(new UserData()
        {
            ID = 5,
            Name = "David Mortal",
            HeadIcon = "ui/call/Head5",
            CharPic = "ui/call/Picture5",
            Video = "Video5",
            Follower = 298,
            Following = 65,
            Introduction = "Grand Slam dreams & weekend warrior realities. Covering tennis from all angles.",
            Cared = false,
        });
        _userDataList.Add(new UserData()
        {
            ID = 6,
            Name = "Smile",
            HeadIcon = "ui/call/Head6",
            CharPic = "ui/call/Picture6",
            Video = "Video6",
            Follower = 763,
            Following = 3,
            Introduction = "Tennis fanatic. Gear geek. Match analyst. Serving up fresh tennis content daily.",
            Cared = true,
        });

        SaveUserDataList();
    }

    private void LoadDefaultBlogDataList()
    {
        _blogDataList.Clear();
        _blogDataList.Add(new BlogData()
        {
            ID = 1,
            UserData = _userDataList[0],
            ClapCount = 3,
            BlogPic = "ui/call/Picture1",
            CommentList = new()
            {
                new CommentData()
                {
                    Name = "Dolly",
                    HeadIcon = "ui/call/Head6",
                    Content = "You were on fire today!",
                },
            },
            Description = "My tennis skills have improved a bit today. Welcome to communicate with me.",
        });
        _blogDataList.Add(new BlogData()
        {
            ID = 2,
            UserData = _userDataList[3],
            ClapCount = 1,
            BlogPic = "ui/call/Picture4",
            CommentList = new()
            {
                new CommentData()
                {
                    Name = "Smile",
                    HeadIcon = "ui/call/Head6",
                    Content = "I want to join you!",
                },
                new CommentData()
                {
                    Name = "David Mortal",
                    HeadIcon = "ui/call/Head5",
                    Content = "So good!",
                },
            },
            Description = "Can someone play tennis with me?",
        });

        SaveBlogDataList();
    }

    private void SaveUserDataList()
    {
        string json = JsonConvert.SerializeObject(_userDataList, Formatting.Indented);
        PlayerPrefs.SetString("UserDataList", json);
        this.DispatchEvent(Witness<OnSelfUserDataUpdatedEvent>._, _selfUserData);
    }

    public void SaveSelfUserData()
    {
        string json = JsonConvert.SerializeObject(_selfUserData, Formatting.Indented);
        PlayerPrefs.SetString("SelfUserData", json);
    }

    private void SaveBlogDataList()
    {
        string json = JsonConvert.SerializeObject(_blogDataList, Formatting.Indented);
        PlayerPrefs.SetString("BlogDataList", json);
    }

    private void SaveUserChatDataList()
    {
        string json = JsonConvert.SerializeObject(_userChatDataList, Formatting.Indented);
        PlayerPrefs.SetString("UserChatDataList", json);
    }

    public UserData GetUserDataByID(int id) => _userDataList.Find(x => x.ID == id);

    public void CareUser(int id)
    {
        if (_userDataList == null)
            return;

        var userData = GetUserDataByID(id);
        if (userData == null)
            return;

        userData.Cared = true;
        SaveUserDataList();
        this.DispatchEvent(Witness<OnCaredUserEvent>._, userData);
    }

    public void SetSelfName(string name)
    {
        if (_selfUserData == null)
            return;

        _selfUserData.Name = name;
    }

    public void SetHeadIcon(string icon)
    {
        if (_selfUserData == null)
            return;

        _selfUserData.HeadIcon = icon;
    }

    public void SetCharPic(string pic)
    {
        if (_selfUserData == null)
            return;

        _selfUserData.CharPic = pic;
    }

    public void SetIntroduction(string intro)
    {
        if (_selfUserData == null)
            return;

        _selfUserData.Introduction = intro;
    }

    public void SendChatData(UserData userData, string content)
    {
        var targetUserChatData = _userChatDataList.Find(u => u.UserID == userData.ID);
        if (targetUserChatData == null)
        {
            targetUserChatData = new UserChatData();
            targetUserChatData.ChatList = new();
            targetUserChatData.UserID = userData.ID;
            _userChatDataList.Add(targetUserChatData);
        }

        var chatData = new ChatData()
        {
            HeadIcon = _selfUserData.HeadIcon,
            Content = content,
            IsSelf = true,
        };
        targetUserChatData.ChatList.Add(chatData);
        SaveUserChatDataList();
        this.DispatchEvent(Witness<OnSendMessageEvent>._, chatData);
    }

    public void SendBlogComment(int blogID, string content)
    {
        var blogData = _blogDataList.Find(x => x.ID == blogID);
        if (blogData == null)
        {
            Debug.LogError("Blog not found");
            return;
        }

        var selfUserData = _selfUserData;
        var commentData = new CommentData()
        {
            Content = content,
            HeadIcon = selfUserData.HeadIcon,
            Name = selfUserData.Name,
        };
        blogData.CommentList.Add(commentData);
        SaveBlogDataList();
        this.DispatchEvent(Witness<OnSendBlogCommentEvent>._, commentData);
    }

    public void SendBlogClap(int blogID)
    {
        var blogData = _blogDataList.Find(x => x.ID == blogID);
        if (blogData == null)
        {
            Debug.LogError("Blog not found");
            return;
        }

        if (blogData.Clapped)
        {
            blogData.Clapped = false;
            blogData.ClapCount--;
        }
        else
        {
            blogData.Clapped = true;
            blogData.ClapCount++;
        }

        SaveBlogDataList();
        this.DispatchEvent(Witness<OnBlogDataUpdatedEvent>._, blogData);
    }

    public void CreateBlog(BlogData blogData)
    {
        _blogDataList.Insert(0, blogData);
        SaveBlogDataList();
        this.DispatchEvent(Witness<OnBlogDataUpdatedEvent>._, blogData);
    }

    public int GetAIActivityToggleIndex(int type)
    {
        return PlayerPrefs.GetInt($"AIActivityToggleIndex{type}", -1);
    }

    public void SaveAIActivityToggleIndex(int type, int index)
    {
        PlayerPrefs.SetInt($"AIActivityToggleIndex{type}", index);
    }

    public void SaveUserLoginInfo(string email, string password)
    {
        PlayerPrefs.SetString("Email", email);
        PlayerPrefs.SetString("Password", password);
    }

    public bool CheckHasAccount()
    {
        var email = PlayerPrefs.GetString("Email", "");
        return !string.IsNullOrEmpty(email);
    }

    public void CaredArticle(ArticleData articleData)
    {
        articleData.Cared = !articleData.Cared;
        SaveArticleDataList();
        this.DispatchEvent(Witness<OnArticleDataUpdatedEvent>._, articleData);
    }

    private bool _isClearStage = false;

    private string EscapeJsonString(string input)
    {
        return input.Replace("\\", "\\\\") // 转义反斜杠
            .Replace("\"", "\\\"") // 转义双引号
            .Replace("\n", "\\n") // 转义换行符
            .Replace("\r", "\\r") // 转义回车符
            .Replace("\t", "\\t") // 转义制表符
            .Replace("\b", "\\b") // 转义退格符
            .Replace("\f", "\\f"); // 转义换页符
    }

    private string GenerateJsonPayload(int roleId, string text)
    {
        // if (!_chatInfoList.ContainsKey(roleId)) return "{}";

        var robotInfo = "";
        robotInfo += $"you a tennis AI  ";


        StringBuilder jsonBuilder = new StringBuilder();
        jsonBuilder.Append("{\"contents\": [{\"parts\": [");

        // 添加自定义的系统指令
        jsonBuilder.Append("{\"text\": \"").Append(EscapeJsonString(robotInfo)).Append("\"},");
        jsonBuilder.Append("{\"text\": \"").Append(text).Append("\"}");
        
        jsonBuilder.Append("]}]}");

        return jsonBuilder.ToString();
    }

    private string GetDefaultAnswer(string msg)
    {
        // var messageConfig = ConfigManager.Instance.GetConfig<LocalReplyConfigTable>();
        // var talkCache = msg.ToLower();
        // foreach (var configRow in messageConfig.Rows)
        // {
        //     if (talkCache.Contains(configRow.Value.Id))
        //     {
        //         var answers = configRow.Value.Reply;
        //         var randomIndex = UnityEngine.Random.Range(0, answers.Count);
        //         return answers[randomIndex];
        //     }
        // }
        // var defaultAnswers = messageConfig.GetRowData("default").Reply;
        // var defaultRandomIndex = UnityEngine.Random.Range(0, defaultAnswers.Count);
        // return defaultAnswers[defaultRandomIndex];
        return "Sorry, I couldn't understand your request.";
    }

    private string ParseGeminiResponse(string jsonResponse)
    {
        try
        {
            JObject json = JObject.Parse(jsonResponse);
            return json["candidates"][0]["content"]["parts"][0]["text"].ToString();
        }
        catch (Exception ex)
        {
            Debug.LogError("Error parsing Gemini response: " + ex.Message);
            return "Sorry, I couldn't understand your request.";
        }
    }

    public IEnumerator SendChat(
        int roleId,
        string sendInfo = "",
        string imageUrl = "",
        string videoUrl = "")
    {
        _isClearStage = false;
        var roleIdCache = roleId;
        var apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key=";
        var apiKey = "AIzaSyBLFBKSaXtosmLiZc6ZY2fUprTwAgnwnMI";
        var fullUrl = apiUrl + apiKey;

        // 构造 JSON 请求
        string jsonData = GenerateJsonPayload(roleIdCache, sendInfo);
        using UnityWebRequest request = new UnityWebRequest(fullUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.timeout = 5;

        yield return request.SendWebRequest();

        if (_isClearStage)
            yield return null;
        var answer = GetDefaultAnswer(sendInfo);

        if (request.result == UnityWebRequest.Result.Success)
            answer = ParseGeminiResponse(request.downloadHandler.text);
        else
            Debug.LogError("Error: " + request.error + "\nResponse: " + request.downloadHandler.text);

        if (roleIdCache == -1)
        {
            this.DispatchEvent(Witness<OnAIChatDataUpdatedEvent>._, new ChatData()
            {
                HeadIcon = "ui/ai/Frame_4",
                Content = answer,
                IsSelf = false,
            });
        }
    }

    public void BlockUser(int userID)
    {
        var userData = GetUserDataByID(userID);
        if  (userData == null)
            return;

        userData.Blocked = true;
        SaveUserDataList();
        this.DispatchEvent(Witness<OnCaredUserEvent>._, userData);
    }

    public void BlockBlog(int blogID)
    {
        var blogData = GetBlogDataList().Find(b => b.ID == blogID);
        if (blogData == null)
            return;

        blogData.Blocked = true;
        SaveBlogDataList();
        this.DispatchEvent(Witness<OnBlogDataUpdatedEvent>._, blogData);
    }
    

    public void ClearAIChat()
    {
        _isClearStage = false;
    }

    #region 从手机读取头像

    public static event Action<Texture2D> OnAvatarUpdated;

    Texture2D ScaleWithRenderTexture(Texture2D source, int width, int height)
    {
        RenderTexture rt = RenderTexture.GetTemporary(width, height);
        Graphics.Blit(source, rt);

        Texture2D result = new Texture2D(width, height);
        RenderTexture.active = rt;
        result.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        result.Apply();

        RenderTexture.ReleaseTemporary(rt);
        return result;
    }

    public void SetTextureToImage(Texture2D texture, Image targetImage)
    {
        // Step 1: 创建Sprite
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height), // 纹理范围
            new Vector2(0.5f, 0.5f), // 轴心点（居中）
            pixelsPerUnit: 100 // 每单位像素数
        );

        // Step 2: 设置给Image组件
        targetImage.sprite = sprite;

        // Step 3: 调整Image显示（可选）
        targetImage.preserveAspect = true; // 保持宽高比
    }

    // 加载本地保存的头像
    public static Texture2D LoadSavedAvatar()
    {
        string path = Path.Combine(Application.persistentDataPath, "avatar.png");
        if (File.Exists(path))
        {
            byte[] data = File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(data);
            return tex;
        }

        return null;
    }

    public static Texture2D LoadSavedPhoto(string path)
    {
        if (File.Exists(path))
        {
            byte[] data = File.ReadAllBytes(path);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(data);
            return tex;
        }

        return null;
    }

    #endregion
}

public class OnCaredUserEvent : EventBase<UserData>
{
    public UserData UserData => Field1;
}

public class OnSendMessageEvent : EventBase<ChatData>
{
    public ChatData ChatData => Field1;
}

public class OnSendBlogCommentEvent : EventBase<CommentData>
{
    public CommentData CommentData => Field1;
}

public class OnBlogDataUpdatedEvent : EventBase<BlogData>
{
    public BlogData BlogData => Field1;
}

public class OnArticleDataUpdatedEvent : EventBase<ArticleData>
{
    public ArticleData ArticleData => Field1;
}

public class OnAIChatDataUpdatedEvent : EventBase<ChatData>
{
    public ChatData ChatData => Field1;
}

public class OnPhotoSelectEvent : EventBase<Texture2D, string>
{
    public Texture2D Texture => Field1;
    public string FilePath => Field2;
}

public class OnSelfUserDataUpdatedEvent : EventBase<UserData>
{
    public UserData UserData => Field1;
}

public class OnCoinCountUpdatedEvent : EventBase
{
}

public class OnBlockUserEvent : EventBase
{
    
}