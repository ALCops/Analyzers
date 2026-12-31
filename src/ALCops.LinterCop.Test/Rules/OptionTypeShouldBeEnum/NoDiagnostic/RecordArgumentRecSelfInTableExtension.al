tableextension 50100 MyTableExtension extends "Dep Table"
{
    var
        [|GlobalProcMode|]: Option "None","Allow deletion",Match;
        [|GlobalFilterMode|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        Rec.SetMode(ProcMode);
        Rec.SetRange(Mode, FilterMode);
    end;

    procedure MyGlobalProcedure()
    begin
        Rec.SetMode(GlobalProcMode);
        Rec.SetRange(Mode, GlobalFilterMode);
    end;
}
