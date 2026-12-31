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
    procedure Compute() Result: Record MyTable
    begin
        Result.Result := 5;
        [|exit(Result);|]
    end;
}
