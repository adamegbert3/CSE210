using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Foundation1 World!");
        List<Video> videos = new List<Video>();

        // make a video

        Video video1 = new Video("Video Title", "Author Name", 120);

        Comment comment1 = new Comment("Commenter Name", "This is a comment.");

        Comment commenttoo1 = new Comment("Commenter Name2", "This is a comment too.");

        Comment commentalso1 = new Comment("Commenter Name3", "This is a comment also.");

        Video video2 = new Video("Video Title2", "Author Name2", 90);

        Comment comment2 = new Comment("Commenter Name", "This is a comment.");

        Comment commenttoo2 = new Comment("Commenter Name2", "This is a comment too.");

        Comment commentalso2 = new Comment("Commenter Name3", "This is a comment also.");

        Video video3 = new Video("Video Title3", "Author Name3", 60);

        // make a comment
        Comment comment3 = new Comment("Commenter Name", "This is a comment.");

        Comment commenttoo3 = new Comment("Commenter Name2", "This is a comment too.");

        Comment commentalso3 = new Comment("Commenter Name3", "This is a comment also.");

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);


        video1.AddComment(comment1);
        video1.AddComment(commenttoo1);
        video1.AddComment(commentalso1);
        
        video2.AddComment(comment2);
        video2.AddComment(commenttoo2);
        video2.AddComment(commentalso2);

        video3.AddComment(comment3);
        video3.AddComment(commenttoo3);
        video3.AddComment(commentalso3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Video Title: {video.GetTitle()}, \n Author Name: {video.GetAuthor()} \n Video Length in Seconds: {video.GetLength()}\n Comments Count: {video.GetCommentNum()}");
            
            foreach (Comment currentComment in video.GetComments())
        {
            Console.WriteLine($"Comment Name: {currentComment.GetCommentName()}, \n Comment Text: {currentComment.GetCommentText()}");
        }
        }
        
        


    }
}