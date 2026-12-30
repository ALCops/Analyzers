codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyEncoding: TextEncoding;
    begin
        MyEncoding := [|textencoding|]::[|utf8|];
        MyEncoding := [|myencoding|]::[|Utf8|];
        Session.LogMessage('0000', 'Text', [|verbosity|]::[|normal|], [|Dataclassification|]::[|Systemmetadata|], [|telemetryscope|]::[|all|], 'Key', 'Value');
    end;
}