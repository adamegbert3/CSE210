using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Foundation3 World!");
// for lecture
        Address washAddress = new Address("450 Overland Ave", "Burley", "ID", "USA", "83318");

        Lecture loadingLecture = new Lecture("Leads", "25", "Loading Cars in Car Wash Lecture", "Learn how to load cars on to a belt at a car wash.", new DateTime(2027, 1, 2), new DateTime(2027, 1, 2, 18, 30, 0), washAddress);
        Console.WriteLine(loadingLecture.StandardDetails()); Console.WriteLine(loadingLecture.DetailsWithSpeakerCapacity());
        Console.WriteLine(loadingLecture.ShortDetails("Lecture"));

// for reception
        Reception weddingReception = new Reception("wash@weddingreception.com", "Reception", "Come to the reception and wash your car.", new DateTime(1987, 6, 2), new DateTime(1987, 6, 2, 19, 0, 0), washAddress);
        Console.WriteLine(weddingReception.StandardDetails());
        Console.WriteLine(weddingReception.DetailsWithEmail());
        Console.WriteLine(weddingReception.ShortDetails("Reception"));

// for outdoor gathering
        OutdoorGathering gatheringWash = new OutdoorGathering("Warm and Sunny", "Gather at the Wash", "Come to the wash and party!", new DateTime(1944, 10, 9), new DateTime(1944, 10, 9, 15, 0, 0), washAddress);
        Console.WriteLine(gatheringWash.StandardDetails());
        Console.WriteLine(gatheringWash.DetailsWithWeather());
        Console.WriteLine(gatheringWash.ShortDetails("Outdoor Gathering"));

    }
}