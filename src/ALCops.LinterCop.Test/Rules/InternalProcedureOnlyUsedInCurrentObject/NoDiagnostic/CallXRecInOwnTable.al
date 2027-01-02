table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller()
    begin
        xRec.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
