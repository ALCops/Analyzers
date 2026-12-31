codeunit 50100 "Posted Entry"
{
    procedure MyProcedure()
    var
        MyCodeunit: Codeunit "Posted Entry";
    begin
        if [|Count() = 0|] then;
        if [|MyCodeunit.Count() = 0|] then;
    end;

    procedure Count(): Integer
    begin
    end;
}
