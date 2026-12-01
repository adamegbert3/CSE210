public class Menu {

public Menu(List<string> options, List<Action> actions)
    {
        _options = options;
        _actions = actions;
    }

private List<string> _options;

private List<Action> _actions;

public void DisplayAndRun()
    {
        int optionCount = 0;
        foreach (string option in _options)
        {
            optionCount++;
            Console.WriteLine($"{optionCount}. {option}");
            
        }
        int optionChoice = int.Parse(Console.ReadLine());
        optionChoice--;

        Action selectedOption = _actions[optionChoice];
    
    selectedOption.Invoke();
    }
    

}