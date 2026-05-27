
using System.Text.Json;

namespace regexp01;

internal interface iJsonDocProvider
{
    JsonDocument theJsonDoc { get; }
}

internal class jsonDocProvider : iJsonDocProvider
{
    private JsonDocument theJsonDoc;

    public jsonDocProvider()
    {
        var isiFile = System.IO.File.ReadAllText(@"incomingRequest.json");
        theJsonDoc = JsonDocument.Parse(isiFile);
    }

    JsonDocument iJsonDocProvider.theJsonDoc => theJsonDoc;
}
