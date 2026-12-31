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
    procedure Compute(var MyRecord: Record MyTable) Result: Integer
    begin
        with MyRecord do
            Result := 5;
        [|exit(1);|]
    end;
}
