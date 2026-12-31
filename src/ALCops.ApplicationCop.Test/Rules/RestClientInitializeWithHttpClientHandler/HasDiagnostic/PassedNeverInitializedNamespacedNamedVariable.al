namespace MyPublisher.MyExtension.MyAppDomain;

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure DoSomething()
    var
        [|RestClient|]: Codeunit "Rest Client";
        MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        MyTable.PassClient(RestClient);
    end;

    procedure PassClient(RC: Codeunit "Rest Client")
    begin
        RC.Get('https://example.com');
    end;
}

codeunit 2350 "Rest Client"
{
    procedure Initialize()
    begin
    end;

    procedure Initialize(HttpClientHandler: Interface "Http Client Handler")
    begin
    end;

    procedure Initialize(HttpAuthentication: Interface "Http Authentication")
    begin
    end;

    procedure Create(HttpClientHandler: Interface "Http Client Handler"): Codeunit "Rest Client"
    begin
    end;

    procedure Get(RequestUri: Text)
    begin
    end;
}

interface "Http Client Handler"
{
    procedure Send(CurrHttpClientInstance: HttpClient; HttpRequestMessage: HttpRequestMessage; var HttpResponseMessage: HttpResponseMessage): Boolean;
}

interface "Http Authentication"
{
    procedure IsAuthenticationRequired(): Boolean;
}
