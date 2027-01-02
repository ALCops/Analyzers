table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller()
    var
        Parent: Record MyTable;
        MyInteger: Integer;
    begin
        MyInteger := Parent.MyProcedure;
    end;

    internal procedure [|MyProcedure|](): Integer
    begin
    end;
}
