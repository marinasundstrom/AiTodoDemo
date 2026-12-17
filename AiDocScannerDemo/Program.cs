
using OpenAI.Responses;

#pragma warning disable OPENAI001

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")!;

var client = new ResponsesClient(apiKey);

var pdf = BinaryData.FromBytes(
    await File.ReadAllBytesAsync("evidence.pdf")
);

ResponseResult response = await client.CreateResponseAsync(
    "gpt-4.1",
    [
        ResponseItem.CreateUserMessageItem(
            [
                ResponseContentPart.CreateInputFilePart(
                    pdf,
                    "application/pdf",
                    "evidence.pdf"
                ),
                ResponseContentPart.CreateInputTextPart("""
                    You are an insurance claims evidence analyst.

                    Examine the attached supporting document.

                    Identify:
                    1. The document type.
                    2. The important facts stated in the document.
                    3. Any dates, amounts, or relevant parties.
                    4. What claims the document appears to support.
                    5. Missing information or inconsistencies.

                    For each important finding, include a
                    supporting quotation and page number.

                    Distinguish between:
                    - Facts explicitly stated in the document.
                    - Your interpretations.
                    - Information that cannot be verified.

                    Do not assume that the document is authentic.
                    Do not make a final insurance coverage decision.
                    """)
            ]
        )
    ]
);

Console.WriteLine(response.GetOutputText());
