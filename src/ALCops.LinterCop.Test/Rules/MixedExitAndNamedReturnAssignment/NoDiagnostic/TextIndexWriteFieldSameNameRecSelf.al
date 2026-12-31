table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Text[50]) { }
    }

    procedure Compute() Result: Text
    begin
        Rec.Result[1] := 'A';
        [|exit('B');|]
    end;
}
