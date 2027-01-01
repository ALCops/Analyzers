codeunit 50100 MyCodeunit
{
    trigger OnRun()
    begin
        this.MyInteger := 42;
    end;

    internal procedure [|MyInteger|](NewIntegerValue: Integer)
    begin
    end;
}
