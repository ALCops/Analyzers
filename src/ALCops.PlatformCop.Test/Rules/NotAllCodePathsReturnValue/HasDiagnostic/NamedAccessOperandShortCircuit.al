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
    procedure [|Build|](No: Code[20]; A: Boolean) Result: Record MyTable
    var
        Numbers: array[2] of Integer;
    begin
        Numbers[Pick(A and Result.Get(No))] := 1;
    end;

    local procedure Pick(Found: Boolean): Integer
    begin
        if Found then
            exit(1);
        exit(2);
    end;
}
