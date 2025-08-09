// Matches JSON from https://jsonplaceholder.typicode.com/posts/1
public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
}

// Matches JSON from https://api.agify.io/?name=michael
public class AgePrediction
{
    public string Name { get; set; }
    public int? Age { get; set; } // Made nullable to handle cases where age might not be returned
}

// Matches JSON from https://catfact.ninja/fact
public class CatFact
{
    public string Fact { get; set; }
}
