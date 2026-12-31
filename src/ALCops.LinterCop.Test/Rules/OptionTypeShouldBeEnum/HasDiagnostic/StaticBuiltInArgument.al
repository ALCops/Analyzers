codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        [|BareMode|]: Option "None","Allow deletion",Match;
        [|QualifiedMode|]: Option "None","Allow deletion",Match;
    begin
        Message('%1', BareMode);
        Dialog.Message('%1', QualifiedMode);
    end;
}
