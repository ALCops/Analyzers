table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    procedure MyProcedure()
    var
        i: Integer;
    begin
        i := [|this.Count() + 0|];
        i := [|this.Count() - 0|];
        i := [|0 - this.Count()|];
    end;
}
