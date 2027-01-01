table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure Caller()
    begin
        this.MyInteger := 42;
    end;

    internal procedure [|MyInteger|](NewIntegerValue: Integer)
    begin
    end;
}
