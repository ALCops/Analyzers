codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyInteger: Integer): Integer
    begin
        exit(MyInteger);
    end;

    local procedure Caller()
    begin
        MyProcedure(1, 'x');
    end;
}
