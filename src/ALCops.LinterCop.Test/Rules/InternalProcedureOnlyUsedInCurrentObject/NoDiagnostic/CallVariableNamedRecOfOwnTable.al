table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller(Rec: Record MyTable)
    begin
        Rec.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
