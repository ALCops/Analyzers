report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        var
            [|ProcMode|]: Option "None","Allow deletion",Match;
            [|FilterMode|]: Option "None","Allow deletion",Match;
        begin
            this.Rec.SetMode(ProcMode);
            this.Rec.SetRange(Mode, FilterMode);
        end;
    }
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
