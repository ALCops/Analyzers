namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    var
        GlobalRecord: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
        [|GlobalProcMode|]: Option "None","Allow deletion",Match;
        [|GlobalFilterMode|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        MyRecord: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        MyRecord.SetMode(ProcMode);
        MyRecord.SetRange(Mode, FilterMode);
    end;

    procedure MyGlobalProcedure()
    begin
        GlobalRecord.SetMode(GlobalProcMode);
        GlobalRecord.SetRange(Mode, GlobalFilterMode);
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
