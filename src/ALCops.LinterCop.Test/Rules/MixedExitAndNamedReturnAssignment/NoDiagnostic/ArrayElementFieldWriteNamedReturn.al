table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure Compute() Result: array[2] of Record MyTable
    begin
        Result[1].Result := 5;
        [|exit;|]
    end;
}
