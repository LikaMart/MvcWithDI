namespace MvcWithDI.Services;

public interface IGreetingService
{
    string GetGreeting();
}

// მისალმება დღის მონაკვეთის მიხედვით.
// დარეგისტრირებულია როგორც Transient - ყოველ inject-ზე ახალი ობიექტი.
public class GreetingService : IGreetingService
{
    public string GetGreeting() => DateTime.Now.Hour switch
    {
        < 12 => "დილა მშვიდობისა!",
        < 18 => "შუადღე მშვიდობისა!",
        _ => "საღამო მშვიდობისა!"
    };
}
