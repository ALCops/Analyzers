table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Value; DateTime) { }
    }

    procedure MyProcedure()
    var
        MyDate: Date;
    begin
        MyDate := [|DT2Date(this.Value)|];
    end;
}
