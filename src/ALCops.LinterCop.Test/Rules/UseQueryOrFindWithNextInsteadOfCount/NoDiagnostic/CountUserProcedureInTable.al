table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|Count(1) = 1|] then;
        if [|Rec.Count(1) = 1|] then;
    end;

    procedure Count(MyParameter: Integer): Integer
    begin
    end;
}
