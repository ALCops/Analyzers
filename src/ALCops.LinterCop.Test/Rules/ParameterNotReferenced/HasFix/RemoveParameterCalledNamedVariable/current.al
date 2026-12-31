codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyInteger: Integer; [|MyText: Text|]): Integer
    begin
        exit(MyInteger);
    end;

    local procedure Caller()
    var
        MyCodeunit: Codeunit MyCodeunit;
    begin
        MyCodeunit.MyProcedure(1, 'x');
    end;
}
