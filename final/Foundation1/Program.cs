using System;

class Program
{
    // ------------------------------------
    // Define member variables.
    // ------------------------------------

    private static List<Video> _videos = new List<Video>();

    // ------------------------------------
    // Define methods.
    // ------------------------------------

    private static void DisplayVideos()
    {
        foreach (Video video in _videos)
        {
            video.Display();
        }
    }

    static void Main(string[] args)
    {
        Console.Clear();
        
        Video videoOne = new Video(
            "TotK FIXES the Zelda Timeline?!",
            "Outcast Penguin",
            "37.13",
            []);
        
        Comment commentOne = new Comment(
            "TechMeisterGringo219",
            "It was a ton of fun putting this together, so we hope you all like it!");
        videoOne.StoreComment(commentOne);
        
        Comment commentTwo = new Comment(
            "trinitysxxi",
            "I really love that finally someone explained the time travel in Skyward\n" +
            "        Sword correctly, it frustrates me so much when bigger channels dismiss it.");
        videoOne.StoreComment(commentTwo);

        Comment commentThree = new Comment(
            "ProfessorChasG",
            "Plot Twist: Nintendo messed up big-time by giving Skyward Sword two endings.");
        videoOne.StoreComment(commentThree);

        _videos.Add(videoOne);
        
        Video videoTwo = new Video(
            "Hylian Civil War - SECRETS REVEALED!!!",
            "Outcast Penguin",
            "30.31",
            []);

        Comment commentFour = new Comment(
            "TheJadeYCat",
            "If they remake Ocarina for Switch 2, you can bet we're gonna get a\n" +
            "        Hyrule Warriors Hyrulian Civil War game a few years later.");
        videoTwo.StoreComment(commentFour);

        Comment commentFive = new Comment(
            "TechMeisterGringo219",
            "This was a tough one! But hope y'all like it!");
        videoTwo.StoreComment(commentFive);

        Comment commentSix = new Comment(
            "jimmyx18",
            "I’d never thought about time running different in Termina than it does\n" +
            "        in Hyrule. Something interesting to think about for sure. Great video!");
        videoTwo.StoreComment(commentSix);

        _videos.Add(videoTwo);
        
        Video videoThree = new Video(
            "HERE'S WHY People Hate Tears of the Kingdom!!",
            "Outcast Penguin",
            "25.58",
            []);
        
        Comment commentSeven = new Comment(
            "InfinityDz",
            "TotK made me realize I hate this new formula. Both games.");
        videoThree.StoreComment(commentSeven);

        Comment commentEight = new Comment(
            "alphagamerdragon7027",
            "Tbh i like fuse ability to make a weapon that i like");
        videoThree.StoreComment(commentEight);

        Comment commentNine = new Comment(
            "gabrielwalton4097",
            "This is me when people compare Dragins Dogma 1, Dark Arisen and 2");
        videoThree.StoreComment(commentNine);

        _videos.Add(videoThree);
            
        DisplayVideos();
    }
}