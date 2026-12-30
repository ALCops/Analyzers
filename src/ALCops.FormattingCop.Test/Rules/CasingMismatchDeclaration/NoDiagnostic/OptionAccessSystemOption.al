codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyEncoding: TextEncoding;
    begin
        MyEncoding := [|TextEncoding|]::[|UTF8|];
        MyEncoding := [|MyEncoding|]::[|UTF8|];
        Session.LogMessage('0000', 'Text', [|Verbosity|]::[|Normal|], [|DataClassification|]::[|SystemMetadata|], [|TelemetryScope|]::[|All|], 'Key', 'Value');
    end;
}