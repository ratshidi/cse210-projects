using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the YouTubeVideos Project.");

        List<Video> videos = new List<Video>();

        Video video1 = new Video("Learn C# in 10 Minutes", "CodeWithAnna", 600);
        video1.AddComment(new Comment("Sam", "Great quick overview!"));
        video1.AddComment(new Comment("Priya", "Finally understood classes."));
        video1.AddComment(new Comment("Lee", "Please make a part 2."));
        videos.Add(video1);

        Video video2 = new Video("Git and GitHub Basics", "DevDaily", 845);
        video2.AddComment(new Comment("Marcus", "The commit part was super clear."));
        video2.AddComment(new Comment("Jo", "Saved me before my assignment."));
        video2.AddComment(new Comment("Aiko", "Can you cover branching next?"));
        videos.Add(video2);

        Video video3 = new Video("Encapsulation Explained", "ClassyCoder", 420);
        video3.AddComment(new Comment("Dana", "The Account example clicked for me."));
        video3.AddComment(new Comment("Tom", "Private by default, got it."));
        video3.AddComment(new Comment("Zoe", "Short and helpful."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLengthInSeconds()} seconds");
            Console.WriteLine($"Number of comments: {video.GetNumberOfComments()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"  {comment.GetName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}

