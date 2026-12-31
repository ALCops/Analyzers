codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyHelper: Codeunit MyHelper;
    begin
        MyHelper.SetStyle := [|'Standard'|];
    end;
}

codeunit 50101 MyHelper
{
    procedure SetStyle(NewStyle: Text)
    begin
    end;
}
