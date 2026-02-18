using System;
using System.Collections.Generic;

class Post
{
    public string Title;
    public string Description;
    public int LikeCount;
    public bool IsPublished;
    public List<string> Comments;

    public Post(string title, string description)
    {
        Title = title;
        Description = description;

         }

    public void Publish()
    {
        Console.WriteLine("The post is published.");
        IsPublished = true;
    }

    public void Like()
    {
        LikeCount++;
    }

    public void Comment(string message)
    {
        Comments.Add(message);
        Console.WriteLine($"Comment added: {message}");
    }

    public void GetInfo()
    {
        Console.WriteLine($"{Title} – {Description} – number of Likes: {LikeCount}");
    }
}
