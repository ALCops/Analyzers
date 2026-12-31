tableextension 50100 MyTableExtension extends "Dep Table"
{
    procedure MyProcedure()
    var
        [|ArgumentMode|]: Option "None","Allow deletion",Match;
        [|SetterMode|]: Option "None","Allow deletion",Match;
    begin
        Rec.SetOwnMode(ArgumentMode);
        Rec.SetOwnMode := SetterMode;
    end;

    procedure SetOwnMode(Mode: Integer)
    begin
    end;
}
