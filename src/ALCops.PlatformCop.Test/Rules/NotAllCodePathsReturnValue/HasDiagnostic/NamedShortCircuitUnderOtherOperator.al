table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure [|Build|](No: Code[20]; A: Boolean; B: Boolean) Result: Record MyTable
    var
        Ok: Boolean;
    begin
        Ok := (A and Result.Get(No)) = B;
    end;
}
