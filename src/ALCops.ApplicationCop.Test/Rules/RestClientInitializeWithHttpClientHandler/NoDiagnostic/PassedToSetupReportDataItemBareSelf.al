report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            var
                [|RestClient|]: Codeunit "Rest Client";
            begin
                PassClient(RestClient);
                RestClient.Get('https://example.com');
            end;
        }
    }

    procedure PassClient(RC: Codeunit "Rest Client")
    var
        MyHandler: Codeunit MyHttpClientHandler;
    begin
        [|RC.Initialize(MyHandler)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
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

codeunit 50101 MyHttpClientHandler implements "Http Client Handler"
{
    procedure Send(CurrHttpClientInstance: HttpClient; HttpRequestMessage: HttpRequestMessage; var HttpResponseMessage: HttpResponseMessage): Boolean
    begin
    end;
}
