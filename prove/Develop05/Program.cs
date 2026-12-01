using System;

// For my stretch challenge, I decided to add when they last completed a goal, so if they are consistent, they will be able to complete more goals, but if they haven't done one in a while, it can be a wake up call to get more done.

class Program
{
    private static bool _stopProgram = false;
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Develop05 World!");

        // create a user data object
        UserData userData = new UserData();

        // list menu labels
        List<string> menuOptions = new List<string>()
        {
            "Create New Goal",
            "Display Goals",
            "Record Event",
            "Save Goals",
            "Load Goals",
            "Quit"
        };

        // create a matching list of actions referencing the methods
        List<Action> menuActions = new List<Action>()
        {
            userData.CreateGoal,
            userData.DisplayGoals,
            userData.RecordEvent,
            userData.Save,
            userData.Load,
            Quit
        };
        // create a Menu object using the two lists as constructor arguments. Follow the object-creation pattern you used for UserData, but supply menuOptions and menuActions.
        Menu menu = new Menu(menuOptions, menuActions);
        while (_stopProgram == false)
        {
            // Console.Clear();
            userData.DisplayScore();
            menu.DisplayAndRun();
        }

    }
    static void Quit()
    {
        _stopProgram = true;
    }
}
