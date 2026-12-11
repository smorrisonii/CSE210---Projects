using System;

class Program
{
    static void Main(string[] args)
    {
        Lecture lecture = new Lecture(
            "Graduation Commencement Speech",
            "This year, our neighborhood friend, Mr. Fred Rogers\n" +
            "will give the graduation commencement speech. Participate\n" +
            "with us to send our seniors off with love and inspiration.",
            "June 9th, 2002",
            "3:00 pm",
            new Address(
                "14 North Main Street",
                "Hanover",
                "New Hampshire"
            ),
            "Fred Rogers",
            400
        );

        Reception reception = new Reception(
            "Wedding Reception for John and Jane Dragonball",
            "Goku and Chichi Saiyaman request the honor of your presence\n" +
            "at the wedding reception of Jane and John Dragonball.",
            "April 12th, Age 1000",
            "5:00 pm",
            new Address(
                "9000 North Orange Star Road",
                "South City",
                "Southern District"
            ),
            "notGoku@age1000.com"
        );

        OutdoorGathering outdoorGathering = new OutdoorGathering(
            "The Steve Convention",
            "Is your name Steve? If it is, join us for the annual city\n" +
            "Steve Convention! There will be food, games prizes, and \n" +
            "absolutely no dinosaurs (This year)! Be there or be square!",
            "July 14th, 2027",
            "4:00 pm",
            new Address(
                "1600 NW Banister Drive",
                "Danville",
                "WhoKnows"
            ),
            "Sunny, sunny, sunny!"
        );

        Console.Clear();

        lecture.StandardDetails();
        lecture.FullDetails();
        lecture.ShortDescription();

        Console.WriteLine();

        reception.StandardDetails();
        reception.FullDetails();
        reception.ShortDescription();

        Console.WriteLine();

        outdoorGathering.StandardDetails();
        outdoorGathering.FullDetails();
        outdoorGathering.ShortDescription();
    }
}