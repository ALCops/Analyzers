table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller()
    var
        Parents: array[2] of Record MyTable;
    begin
        Parents[1].MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
