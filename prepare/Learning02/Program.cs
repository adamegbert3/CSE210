using System;
class Program
{
    // Exceed requirements: Instead of using a string for the Date and Time, I used DateTime and used parse to put it back and forth.
    static void Main(string[] args)
    {
        Menu newMenu = new Menu();
        Journal newJournal = new Journal();
        newMenu.StartMenu(newJournal);
    }
}