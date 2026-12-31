table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; "My Filter"; Code[10]) { }
    }

    procedure MyProcedure()
    begin
        Rec.[|"My Filter"|] := '1';
        [|"My Filter"|] := '1';
        [|"My Filter"|][1] := '1';
    end;
}
