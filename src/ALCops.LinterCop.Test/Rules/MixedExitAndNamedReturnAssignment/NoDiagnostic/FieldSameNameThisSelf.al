table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Integer) { }
    }

    procedure Compute() Result: Integer
    begin
        this.Result := 5;
        [|exit(1);|]
    end;
}
