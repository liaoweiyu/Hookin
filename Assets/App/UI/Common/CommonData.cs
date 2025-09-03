using System.Collections;
using System.Collections.Generic;
using App.IosFunction;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 用户数据
/// </summary>
public class UserData
{
    public int ID;//唯一id
    public string Name;//姓名
    public string HeadIcon;//头像
    public bool LocalHead;//本地
    public string CharPic;//图片
    public string Video;//视频
    public bool LocalPic;//本地
    public bool Cared;//已关注
    public int Follower;
    public int Following;
    public string Introduction;//自我介绍
    public bool Blocked;//拉黑

    public void LoadHeadIconSprite(Image image)
    {
        if (LocalPic)
        {
            IOSPhotoManager.Instance.SetTextureToImage(
                IOSPhotoManager.LoadSavedPhoto(HeadIcon), 
                image);
        }
        else
        {
            var picRef = AssetRef.Parse(HeadIcon);
            image.sprite = picRef.Load<Sprite>();
        }
    }
}

/// <summary>
/// 帖子数据
/// </summary>
public class BlogData
{
    public int ID;//唯一id
    public UserData UserData;//用户数据
    public int ClapCount;//点赞数
    public string BlogPic;//图片
    public bool LocalPic;//本地
    public List<CommentData> CommentList = new();//评论
    public string Description;//描述
    public int Tag;//分类
    public bool Clapped;//已点赞
    public bool Blocked;//拉黑

    public void LoadBlogPicSprite(Image image)
    {
        if (LocalPic)
        {
            IOSPhotoManager.Instance.SetTextureToImage(
                IOSPhotoManager.LoadSavedPhoto(BlogPic), 
                image);
        }
        else
        {
            var picRef = AssetRef.Parse(BlogPic);
            image.sprite = picRef.Load<Sprite>();
        }
    }
}

public class ArticleData
{
    public string Title;
    public string ArticlePic;
    public string Content;
    public int Score;
    public bool Cared;
    public bool HasScored;
}

public class CommentData
{
    public string Name;//姓名
    public string HeadIcon;//头像
    public string Content;//评论
}

public class UserChatData
{
    public int UserID;
    public List<ChatData> ChatList = new();
}

public class ChatData
{
    public string HeadIcon;//头像
    public string Content;//内容
    public bool IsSelf;//自己
}

public enum BlogTag
{
    None = 0,
    Hot = 1,
    Popular = 2,
    New = 3,
}
