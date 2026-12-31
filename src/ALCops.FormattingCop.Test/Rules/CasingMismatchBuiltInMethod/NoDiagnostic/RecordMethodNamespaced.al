namespace MyPublisher.MyExtension.MyAppDomain;

table 50100 First
{
    fields
    {
        field(1; Name; Text[50]) { }
    }

    procedure SetValue(NewValue: Text[50])
    begin
    end;
}

table 50101 Second
{
    fields
    {
        field(1; name; Text[50]) { }
    }

    procedure setvalue(NewValue: Text[50])
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        FirstRecord: Record MyPublisher.MyExtension.MyAppDomain.First;
        SecondRecord: Record MyPublisher.MyExtension.MyAppDomain.Second;
    begin
        FirstRecord.[|SetRange|](Name);
        if FirstRecord.[|FindSet|]() then
            FirstRecord.[|Modify|]();
        FirstRecord.[|Modify|];
        if not FirstRecord.[|FindFirst|]() then
            exit;
        if not FirstRecord.[|FindLast|] then
            exit;
    end;
}
