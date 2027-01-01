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
    procedure [|Build|]() Result: Record MyTable
    var
        Numbers: array[2] of Integer;
    begin
        Numbers[FillAndGetIndex(Result)] := 5;
    end;

    local procedure FillAndGetIndex(var MyTable: Record MyTable): Integer
    begin
        MyTable."No." := 'A';
        exit(1);
    end;
}
