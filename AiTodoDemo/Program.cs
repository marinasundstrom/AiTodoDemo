
using System.ComponentModel;
using Microsoft.Extensions.AI;

// Application state
var todos = new List<string>();

// Define the capabilities exposed to the AI
[Description("Adds a new item to the user's todo list.")]
string AddTodo(
    [Description("The title of the todo item")] string title)
{
    todos.Add(title);
    Console.WriteLine($"[APP] Added todo: {title}");
    return $"Todo added: {title}";
}

[Description("Returns all items in the user's todo list.")]
string ListTodos()
{
    Console.WriteLine("[APP] Listing todos");
    return todos.Count == 0
        ? "The todo list is empty."
        : string.Join("\n", todos);
}

// Create the AI client
IChatClient client = new ChatClientBuilder(
    new OpenAI.Chat.ChatClient(
        "gpt-4o-mini",
        Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ).AsIChatClient()
)
.UseFunctionInvocation()
.Build();

// Register the application capabilities
ChatOptions options = new()
{
    Tools =
    [
        AIFunctionFactory.Create(AddTodo),
        AIFunctionFactory.Create(ListTodos)
    ]
};

// Conversation context
List<ChatMessage> history =
[
    new(ChatRole.System, """
        You are a helpful todo assistant.

        You can manage the user's todo list using
        the tools provided by the application.

        Use the tools when the user asks to add
        or list todos.

        Never claim a todo was added unless the
        application confirms it.
        """)
];

Console.WriteLine("AI Todo Assistant (type 'exit' to quit)");

while (true)
{
    Console.Write("\nYou: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input) || input == "exit")
        break;

    history.Add(new ChatMessage(ChatRole.User, input));

    var response = await client.GetResponseAsync(history, options);

    history.AddMessages(response);

    Console.WriteLine($"\nAI: {response.Text}");
}
