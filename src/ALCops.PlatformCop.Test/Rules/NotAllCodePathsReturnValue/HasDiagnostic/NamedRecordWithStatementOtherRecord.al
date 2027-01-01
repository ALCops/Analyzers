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
    procedure [|BuildWithField|]() Result: Record MyTable
    var
        Other: Record MyTable;
    begin
        with Other do
            "No." := 'A';
    end;

    procedure [|BuildOnOnePath|](Input: Integer) Result: Record MyTable
    begin
        with Result do
            if Input = 1 then
                "No." := 'A';
    end;
}
