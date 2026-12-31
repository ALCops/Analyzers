codeunit 50100 MyCodeunit
{
    var
        MyRecord: Record "Dep Table";

    procedure MyProcedure()
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        MyRecord.SetMode(ProcMode);
        MyRecord.SetRange(Mode, FilterMode);
    end;
}
