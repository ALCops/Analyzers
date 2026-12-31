report 50100 MyReport
{
    ProcessingOnly = true;
}

reportextension 50100 MyReportExt extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        begin
            RestClient.Get('https://example.com');
        end;

        var
            // Known false negative: globals of a request page are not collected, so this client is never checked.
            [|RestClient|]: Codeunit "Rest Client";
    }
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
