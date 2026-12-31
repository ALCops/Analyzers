codeunit 50100 MyCodeunit
{
    TableNo = "Dep Table";

    trigger OnRun()
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        SetMode(ProcMode);
        SetRange(Mode, FilterMode);
    end;
}
