codeunit 50100 MyCodeunit
{
    var
        GlobalRecord: Record "Dep Table";
        [|GlobalProcMode|]: Option "None","Allow deletion",Match;
        [|GlobalFilterMode|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        MyRecord: Record "Dep Table";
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
