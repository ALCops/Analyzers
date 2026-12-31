codeunit 50100 MyCodeunit
{
    procedure MyProcedure(var MyRecord: Record "Dep Table")
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        MyRecord.SetMode(ProcMode);
        MyRecord.SetRange(Mode, FilterMode);
    end;
}
