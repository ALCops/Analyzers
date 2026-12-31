codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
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
