namespace ProjectName;

/// <summary>Sample type of the template: greets someone with a configurable greeting.</summary>
public sealed class Class1
{
    private readonly string _greeting;

    /// <summary>Initializes a new instance of the <see cref="Class1"/> class.</summary>
    /// <param name="greeting">The greeting, for example <c>Hello</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="greeting"/> is null, empty or whitespace.</exception>
    public Class1(string greeting)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(greeting);

        _greeting = greeting;
    }

    /// <summary>Builds the greeting for <paramref name="name"/>.</summary>
    /// <param name="name">The name to greet.</param>
    /// <returns>The greeting followed by the name, for example <c>Hello, World!</c>.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null, empty or whitespace.</exception>
    public string Greet(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return $"{_greeting}, {name}!";
    }
}
