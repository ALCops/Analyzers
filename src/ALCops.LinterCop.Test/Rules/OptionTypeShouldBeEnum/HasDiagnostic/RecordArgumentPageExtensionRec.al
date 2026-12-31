pageextension 50100 MyPageExtension extends MyTablePage
{
    procedure MyProcedure()
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        Rec.SetMode(ProcMode);
        Rec.SetRange(Mode, FilterMode);
    end;
}

table 50150 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Mode; Integer) { }
    }

    procedure SetMode(Mode: Integer)
    begin
    end;
}

page 50150 MyTablePage
{
    SourceTable = MyTable;
}
