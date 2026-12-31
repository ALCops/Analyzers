codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record "Dep Table";
        [|ArgumentMode|]: Option "None","Allow deletion",Match;
    begin
        MyRecord.SetOwnMode(ArgumentMode);
    end;
}

tableextension 50100 MyTableExtension extends "Dep Table"
{
    procedure SetOwnMode(Mode: Integer)
    begin
    end;
}
