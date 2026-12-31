codeunit 50100 MyCodeunit
{
    var
        [|RestClient|]: Codeunit "Rest Client";

    procedure DoSomething()
    begin
        this.RestClient := GetConfiguredClient();
        this.RestClient.Get('https://example.com');
    end;

    local procedure GetConfiguredClient(): Codeunit "Rest Client"
    var
        ConfiguredClient: Codeunit "Rest Client";
        MyHandler: Codeunit MyHttpClientHandler;
    begin
        ConfiguredClient.Initialize(MyHandler);
        exit(ConfiguredClient);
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

codeunit 50101 MyHttpClientHandler implements "Http Client Handler"
{
    procedure Send(CurrHttpClientInstance: HttpClient; HttpRequestMessage: HttpRequestMessage; var HttpResponseMessage: HttpResponseMessage): Boolean
    begin
    end;
}
