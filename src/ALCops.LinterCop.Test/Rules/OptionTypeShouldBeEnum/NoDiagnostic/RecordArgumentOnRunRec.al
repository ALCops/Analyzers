codeunit 50100 MyCodeunit
{
    TableNo = "Dep Table";

    trigger OnRun()
    var
        [|ProcMode|]: Option "None","Allow deletion",Match;
        [|FilterMode|]: Option "None","Allow deletion",Match;
    begin
        Rec.SetMode(ProcMode);
        Rec.SetRange(Mode, FilterMode);
    end;
}
