tableextension 50100 MyTableExtension extends MyTable
{
    var
        [|GlobalProcMode|]: Option "None","Allow deletion",Match;
        [|GlobalFilterMode|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        this.SetMode(ProcMode);
        this.SetRange(Mode, FilterMode);
    end;

    procedure MyGlobalProcedure()
    begin
        this.SetMode(GlobalProcMode);
        this.SetRange(Mode, GlobalFilterMode);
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
