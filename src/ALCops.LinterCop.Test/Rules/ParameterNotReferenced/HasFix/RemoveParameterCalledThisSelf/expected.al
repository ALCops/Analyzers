codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyInteger: Integer): Integer
    begin
        exit(MyInteger);
    end;

    local procedure Caller()
    begin
        this.MyProcedure(1, 'x');
    end;
}
