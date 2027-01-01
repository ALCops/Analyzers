codeunit 50100 MyCodeunit
{
    internal procedure [|MyProcedure|](Level: Integer)
    begin
        if Level > 0 then
            MyProcedure(Level - 1);
    end;
}
