codeunit 50100 "Posted Entry"
{
    procedure MyProcedure()
    var
        MyCodeunit: Codeunit "Posted Entry";
    begin
        if [|Count() = 1|] then;
        if [|MyCodeunit.Count() = 1|] then;
    end;

    procedure Count(): Integer
    begin
    end;
}
