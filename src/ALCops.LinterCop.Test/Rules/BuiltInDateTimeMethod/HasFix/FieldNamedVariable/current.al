table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }

    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
        MyDate: Date;
    begin
        MyDate := [|DT2Date(MyRecord."My DateTime")|];
    end;
}
