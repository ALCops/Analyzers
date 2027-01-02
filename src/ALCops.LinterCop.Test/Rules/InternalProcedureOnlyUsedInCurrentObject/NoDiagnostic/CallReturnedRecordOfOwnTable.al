table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller()
    begin
        GetParent().MyProcedure();
    end;

    local procedure GetParent() Parent: Record MyTable
    begin
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
