table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; MyField; Integer) { }
    }

    procedure MyProcedure()
    var
        OtherTable: Record OtherTable;
    begin
        OtherTable.SetAutoCalcFields([|MyField|]);
    end;
}

table 50101 OtherTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; MyField; Integer)
        {
            FieldClass = FlowField;
        }
    }
}
