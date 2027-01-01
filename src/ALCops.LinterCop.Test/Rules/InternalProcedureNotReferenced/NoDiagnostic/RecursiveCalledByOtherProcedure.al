codeunit 50100 MyCodeunit
{
    procedure Caller()
    begin
        MyProcedure(3);
    end;

    internal procedure [|MyProcedure|](Level: Integer)
    begin
        if Level > 0 then
            MyProcedure(Level - 1);
    end;
}
