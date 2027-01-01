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
    procedure [|BuildText|]() Result: Text
    begin
        Result[1] := 'A';
    end;

    procedure [|BuildRecord|]() Result: Record MyTable
    begin
        Result."No."[1] := 'A';
    end;
}
