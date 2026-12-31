pageextension 50100 MyPageExtension extends "Dep Page"
{
    procedure MyProcedure()
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        SetMode(ProcMode);
        SetRange(Mode, FilterMode);
    end;
}
